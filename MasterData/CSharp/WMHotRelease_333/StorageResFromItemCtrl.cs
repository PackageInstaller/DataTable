using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StorageResFromItemCtrl : HotBehaviour
{
	public RectTransform TitleRect;

	public Text Desc;

	public WmCommonButton Button;

	public Button LockedMask;

	public Image ButtomImg;

	public Text ButtonTxt;

	private bool _isStorage = true;

	private GotoType _type;

	private string _param;

	private string _resId;

	private int _count;

	private int _curResId = -1;

	private bool _canJump;

	private bool _canMop;

	private bool _isResourceMap;

	private bool _isNotOpenDay;

	public static StorageResFromItemCtrl GetItem(Transform parent, bool isStorage = true)
	{
		StorageResFromItemCtrl storageResFromItemCtrl = ((!isStorage) ? LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ResInfoTip/ResFromItem", -1, string.Empty).GetHotComponent<StorageResFromItemCtrl>() : LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Storage/StorageResFromItem", -1, string.Empty).GetHotComponent<StorageResFromItemCtrl>());
		storageResFromItemCtrl._isStorage = isStorage;
		return storageResFromItemCtrl;
	}

	public void Init(GotoType type, string param, string desc, bool isJump, int curResId = -1)
	{
		if (desc != "0")
		{
			Desc.text = desc;
		}
		_type = type;
		_param = param;
		_curResId = curResId;
		Button.onClick.AddListener(OnClickGoto);
		if ((object)LockedMask != null)
		{
			LockedMask.onClick.AddListener(OnClickGoto);
		}
		if (type == GotoType.None)
		{
			Button.gameObject.SetActive(value: false);
			if ((object)LockedMask != null)
			{
				LockedMask.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!LocalPlayer.inst.model.new_player_guide_finish)
		{
			Button.gameObject.SetActive(value: false);
			if ((object)LockedMask != null)
			{
				LockedMask.gameObject.SetActive(_isStorage);
			}
			if (_isStorage)
			{
				_canJump = false;
				_canMop = false;
			}
			return;
		}
		Button.gameObject.SetActive(isJump);
		if (!isJump)
		{
			return;
		}
		_isResourceMap = IsResourceMap(_type, _param);
		if (_isStorage)
		{
			if (_type != GotoType.OpenOptionalPack)
			{
				GotoManager.CheckGotoCondition(_type, _param, null, realJump: false, (bool back, object stars) =>
				{
					_canJump = back;
					int num = int.Parse(stars.ToString());
					_canMop = num >= 3 && !FeatureUnlockManager.FeatureLocked(FeatureType.Sweep);
					if (_canJump && _canMop)
					{
						WMResourcesHelper.LoadSpriteToImage(ButtomImg, "Storage", "ui-ck-tc-btn1");
						ButtonTxt.text = "<color=#e2dcc6>" + HotBehaviour.LANG("934") + "</color>";
						if ((object)LockedMask != null)
						{
							LockedMask.gameObject.SetActive(value: false);
						}
					}
					else if (_canJump && !_canMop)
					{
						WMResourcesHelper.LoadSpriteToImage(ButtomImg, "Storage", "ui-ck-tc-btn2");
						ButtonTxt.text = HotBehaviour.LANG("550");
						if ((object)LockedMask != null)
						{
							LockedMask.gameObject.SetActive(value: false);
						}
					}
					else
					{
						Button.gameObject.SetActive(value: false);
						if ((object)LockedMask != null)
						{
							LockedMask.gameObject.SetActive(value: true);
						}
					}
				});
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(ButtomImg, "Storage", "ui-ck-tc-btn2");
				ButtonTxt.text = HotBehaviour.LANG("1925");
				_canJump = true;
			}
		}
		else
		{
			_canJump = true;
		}
	}

	public void OnClickGoto()
	{
		if (_canMop && _canJump)
		{
			CheckMapOpenDay(Mop);
		}
		else if (_canJump)
		{
			GotoManager.CheckGotoCondition(_type, _param, (bool back) =>
			{
				_canJump = back;
				if (!_canJump)
				{
					ShowCannotGotoTips();
				}
				else
				{
					CheckMapOpenDay(Goto);
				}
			}, realJump: false);
		}
		else
		{
			ShowCannotGotoTips();
		}
	}

	private void CheckMapOpenDay(Action doNext)
	{
		if (!_isResourceMap)
		{
			doNext();
			return;
		}
		if (_isNotOpenDay)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1302"));
			return;
		}
		string value = _param.Split('_')[1];
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("chapterid", (object)value);
		RpcClient.inst.RpcWait("main.logic_chapter.on_check_resourse_open", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_isNotOpenDay = !(bool)dictionary2.get_Item("open");
			if (_isNotOpenDay)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1302"));
			}
			else
			{
				doNext();
			}
		}, (string ex) =>
		{
			Debug.LogError("StorageResFromItemCtrl.CheckMapOpen error: " + ex);
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void Mop()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string[] array = _param.Split('_');
		dictionary.set_Item("typeId", (object)int.Parse(array[0]));
		dictionary.set_Item("mapId", (object)array[4]);
		string mapId = array[4];
		RpcClient.inst.RpcWait("main.logic_chapter.on_get_mapData", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dataDic = dictionary2.get_Item("mapData") as Dictionary<string, object>;
			MapRecord mapRecored = new MapRecord(mapId, dataDic);
			MopUpPanelCtrl.Show(mapRecored, LogicCache.GetMapsDicByKey(mapId), null, _resId, _count);
		}, (string err) =>
		{
			Debug.LogError("StorageResFromItemCtrl.Mop error: " + err);
		});
	}

	private void Goto()
	{
		GotoManager.GotoUI(_type, _param, _curResId);
	}

	private bool IsResourceMap(GotoType gotoType, string param)
	{
		return (gotoType == GotoType.Chapter && param.Split('_')[0] == 5.ToString()) || gotoType == GotoType.Resources;
	}

	private void ShowCannotGotoTips()
	{
	}

	public void SaveResCount(string resId, int count)
	{
		_resId = resId;
		_count = count;
	}
}
