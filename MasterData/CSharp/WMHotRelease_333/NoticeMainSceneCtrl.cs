using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoticeMainSceneCtrl : WMBaseDialog
{
	public RawImage Title;

	public RawImage BG0;

	public ToggleGroup Group;

	public ToggleGroup UITop;

	public Toggle DpcomingEvents;

	public Toggle SystemEvents;

	public Toggle DfficialNews;

	public GameObject UIRight;

	public GameObject NoNoticeTips;

	private List<NoticeTittleItemCtrl> _tlttleItemList = new List<NoticeTittleItemCtrl>();

	private List<NoticeInfoItemCtrl> _infoItemList = new List<NoticeInfoItemCtrl>();

	private bool _isOnDp;

	private bool _isOnSy;

	private bool _isOnDf;

	private CallbackVoid _callback;

	public static NoticeMainSceneCtrl GetDialog()
	{
		return LogicUtils.AddChild<NoticeMainSceneCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Notice/NoticeMainScene", -1, string.Empty);
	}

	public void Init(CallbackVoid callback)
	{
		_callback = callback;
		EffectUtils.ShowBlurEffect(gameObject, BG0);
		DpcomingEvents.onValueChanged.AddListener(OnClickDpcomingEvents);
		SystemEvents.onValueChanged.AddListener(OnClickSystemEvents);
		DfficialNews.onValueChanged.AddListener(OnClickDfficialNews);
		_isOnDp = DpcomingEvents.isOn;
		_isOnSy = SystemEvents.isOn;
		_isOnDf = DfficialNews.isOn;
		DpcomingEvents.isOn = true;
	}

	private void OnClickDpcomingEvents(bool isOn)
	{
		if (_isOnDp != isOn)
		{
			_isOnDp = isOn;
			DpcomingEvents.transform.Find("light").gameObject.SetActive(isOn);
			DpcomingEvents.transform.Find("hide").gameObject.SetActive(!isOn);
			if (isOn)
			{
				UIRight.SetActive(value: false);
				ReflishTittles("类型1");
			}
		}
	}

	private void OnClickSystemEvents(bool isOn)
	{
		if (_isOnSy != isOn)
		{
			_isOnSy = isOn;
			SystemEvents.transform.Find("light").gameObject.SetActive(isOn);
			SystemEvents.transform.Find("hide").gameObject.SetActive(!isOn);
			if (isOn)
			{
				UIRight.SetActive(value: false);
				ReflishTittles("类型2");
			}
		}
	}

	private void OnClickDfficialNews(bool isOn)
	{
		if (_isOnDf != isOn)
		{
			_isOnDf = isOn;
			DfficialNews.transform.Find("light").gameObject.SetActive(isOn);
			DfficialNews.transform.Find("hide").gameObject.SetActive(!isOn);
			if (isOn)
			{
				UIRight.SetActive(value: false);
				ReflishTittles("类型3");
			}
		}
	}

	private void ReflishTittles(string typeName)
	{
		Group.transform.DestroyAllChildren();
		_tlttleItemList.Clear();
		string[] value = new string[1] { "NOTICE_MAIN" };
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("types", (object)value);
		dictionary.set_Item("productId", (object)Startup.buildConfig.productId);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_notice_netease.on_getList", dictionary, (object rst) =>
		{
			List<object> list = rst as List<object>;
			if (list.Count == 0)
			{
				NoNoticeTips.SetActive(value: true);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					Dictionary<string, object> dictionary2 = list.get_Item(i) as Dictionary<string, object>;
					if (dictionary2.get_Item("typeName").ToString() == typeName)
					{
						UIRight.SetActive(value: true);
						NoticeTittleItemCtrl noticeTittleItemCtrl = NoticeTittleItemCtrl.Show(Group.gameObject);
						noticeTittleItemCtrl.GetComponent<Toggle>().group = Group;
						noticeTittleItemCtrl.Init(dictionary2, (Dictionary<string, string> back) =>
						{
							Dictionary<string, object> data = new Dictionary<string, object> { ["id"] = back.get_Item("id") };
							RpcHttpClient.inst.RpcHttp("logon.logic_notice_netease.on_getContent", data, (object obj) =>
							{
								if (_infoItemList.Count != 0)
								{
									for (int j = 0; j < _infoItemList.Count; j++)
									{
										HotBehaviour.Destroy(_infoItemList.get_Item(j).gameObject);
									}
									_infoItemList.Clear();
								}
								Dictionary<string, object> item = obj as Dictionary<string, object>;
								NoticeInfoItemCtrl noticeInfoItemCtrl = NoticeInfoItemCtrl.Show(UIRight);
								noticeInfoItemCtrl.Init(item);
								_infoItemList.Add(noticeInfoItemCtrl);
							}, (string err) =>
							{
								Debug.LogError(err);
							});
						});
						_tlttleItemList.Add(noticeTittleItemCtrl);
					}
				}
				bool flag = _tlttleItemList.Count == 0;
				NoNoticeTips.SetActive(flag);
				if (!flag)
				{
					_tlttleItemList.Sort((NoticeTittleItemCtrl x, NoticeTittleItemCtrl y) => x._isRead.CompareTo(y._isRead));
					for (int num = 0; num < _tlttleItemList.Count; num++)
					{
						_tlttleItemList.get_Item(num).transform.SetSiblingIndex(num);
					}
					_tlttleItemList.get_Item(0).GetComponent<Toggle>().isOn = true;
				}
			}
		}, (string err) =>
		{
			Debug.LogError(err);
		}, () =>
		{
			Debug.LogError("NetDef.RPC_NOTICE_LIST Err");
		});
	}

	public void OnClickClose()
	{
		if (_callback != null)
		{
			_callback();
		}
		HideDialog();
	}
}
