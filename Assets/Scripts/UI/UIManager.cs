using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager 
{
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;

    //存储面板的容器
    private Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    //应该一开始 就得到canvas对象
    private Transform canvasTrans;
    private UIManager() 
    {
        //得到场景创建好的Canvas
        canvasTrans = GameObject.Find("Canvas").transform;
        //让Canvas对象过场景 不移除
        //我们都是通过 动态创建 和 动态删除来 显示 隐藏面板的
        GameObject.DontDestroyOnLoad(canvasTrans.gameObject);
        
    }
    //显示面板
    public T ShowPanel<T>() where T:BasePanel
    {
        //只需要保证 泛型T的类型和面板名一致 定一个这样的规则 方便我们使用
        string panelName = typeof(T).Name;

        //是否已经有显示这的该面板 如果有 不用创建 直接返回给外部使用
        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;
        //显示面板 就是 动态创建面板预设体 设置父对象
        //根据得到的 类名 就是我们预设面板名 直接动态创建它即可
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/" + panelName));
        panelObj.transform.SetParent(canvasTrans,false);
        //接着就是得到对应的面板脚本 存储起来
        T panel = panelObj.GetComponent<T>();
        //把面板脚本存储到对应容器中 之后可以方便获取它
        panelDic.Add(panelName, panel);
        //调用显示自己的逻辑
        panel.Show();

        return panel;
    }
    //隐藏面板
    //参数一:如果希望淡出 就默认传true 如果希望直接隐藏,就传false
    public void HidePanel<T>(bool isFade = true) where T : BasePanel
    {
        //根据泛型类型得到面板名字
        string panelName = typeof(T).Name;
        //判断当前显示的面板 有没有该名字的面板
        if (panelDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                panelDic[panelName].Hide(() =>
                {
                    //面板 淡出成功后 希望删除面板
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    //删除面板后 从字典中移除
                    panelDic.Remove(panelName);
                });
            }
            else
            {
                //删除面板
                GameObject.Destroy(panelDic[panelName].gameObject);
                //删除面板后 从字典中移除
                panelDic.Remove(panelName);
            }
        }
    }
    //获取面板
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof (T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }
        //如果没有 直接返回空
        return null;
    }
}
