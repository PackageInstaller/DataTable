using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KitJumpItemCtrl : HotBehaviour
{
	public Text Desc;

	public Button Button;

	public GameObject LockedMask;

	private GotoType _type;

	private string _param;

	private int _curResId = -1;

	private bool _canJump;

	private bool _canMop;

	private bool _isResourceMap;

	private bool _isNotOpenDay;

	public static KitJumpItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardKit/KitJumpItem", -1, string.Empty).GetHotComponent<KitJumpItemCtrl>();
	}

	private void OnDisable()
	{
		Button.onClick.RemoveAllListeners();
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
		if (type == GotoType.None)
		{
			Button.gameObject.SetActive(value: false);
			LockedMask.gameObject.SetActive(value: false);
			return;
		}
		if (!LocalPlayer.inst.model.new_player_guide_finish)
		{
			Button.gameObject.SetActive(value: true);
			LockedMask.gameObject.SetActive(value: true);
			_canJump = false;
			_canMop = false;
			return;
		}
		Button.gameObject.SetActive(isJump);
		if (!isJump)
		{
			return;
		}
		_isResourceMap = IsResourceMap(_type, _param);
		if (_type != GotoType.OpenOptionalPack)
		{
			GotoManager.CheckGotoCondition(_type, _param, null, realJump: false, (bool back, object stars) =>
			{
				_canJump = back;
				int num = int.Parse(stars.ToString());
				_canMop = num >= 3 && !FeatureUnlockManager.FeatureLocked(FeatureType.Sweep);
				if (_canJump && _canMop)
				{
					LockedMask.gameObject.SetActive(value: false);
				}
				else if (_canJump && !_canMop)
				{
					LockedMask.gameObject.SetActive(value: false);
				}
				else
				{
					LockedMask.gameObject.SetActive(value: true);
				}
			});
		}
		else
		{
			_canJump = true;
		}
	}

	public void OnClickGoto()
	{
		if (_canJump)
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
		if (_isResourceMap)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("763"));
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}
}
