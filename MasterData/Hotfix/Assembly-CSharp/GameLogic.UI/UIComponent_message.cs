using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_message : UIComponentBase
{
	private static readonly Vector3 _ARROW_UNFOLD = new Vector3(0f, 0f, -90f);

	public UIWidget uiWidget_content;

	public UI2DSprite uiSprite_from;

	public UILabel uiLabel_name;

	public UILabel uiLabel_sign;

	public UI2DSprite uiSprite_arrow;

	public UINode_message uiNode_inst;

	public UIGrid uiGrid_message;

	private bool _fold = true;

	private GameData_CharacterSMSSender _senderData;

	private List<UINode_message> _listHistory = new List<UINode_message>();

	private List<GameData_CharacterSMS> _listMessage = new List<GameData_CharacterSMS>();

	private TweenAlpha _tween;

	public override void Reset()
	{
		_fold = true;
		_senderData = null;
		for (int i = 0; i < _listHistory.Count; i++)
		{
			Object.Destroy(_listHistory.get_Item(i));
		}
		_listHistory.Clear();
		_listMessage.Clear();
		_tween?.Finish();
		_tween = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_fold = !_fold;
		FoldHistory();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_UnfoldHistory>()?.Invoke(_senderData);
	}

	public void RefreshData(GameData_CharacterSMSSender senderData, List<GameData_CharacterSMS> messageDataList)
	{
		if (senderData == null)
		{
			return;
		}
		_senderData = senderData;
		uiSprite_from.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(senderData.icon);
		uiLabel_name.text = senderData.name;
		uiLabel_sign.text = senderData.sign;
		if (messageDataList != null)
		{
			for (int i = 0; i < messageDataList.Count; i++)
			{
				_listMessage.Add(messageDataList.get_Item(i));
			}
		}
		FoldHistory();
	}

	public void Show(float delay)
	{
		_tween = TweenAlpha.Begin(uiWidget_content.gameObject, 0.2f, 1f, delay);
	}

	public void Hide()
	{
		_fold = true;
		FoldHistory();
		_tween?.Finish();
		_tween = null;
		uiWidget_content.alpha = 0f;
	}

	private void FoldHistory()
	{
		if (_listHistory.Count < _listMessage.Count)
		{
			for (int i = 0; i < _listMessage.Count; i++)
			{
				if (i < _listHistory.Count)
				{
					_listHistory.get_Item(i).RefreshInfo(_listMessage.get_Item(i));
					GLMisc.SetActive(_listHistory.get_Item(i).gameObject, in_enable: true);
					continue;
				}
				UINode_message uINode_message = Object.Instantiate(uiNode_inst, uiGrid_message.gameObject.transform);
				uINode_message.RefreshInfo(_listMessage.get_Item(i));
				GLMisc.SetActive(uINode_message.gameObject, in_enable: true);
				_listHistory.Add(uINode_message);
			}
		}
		else
		{
			for (int j = 0; j < _listHistory.Count; j++)
			{
				if (j < _listMessage.Count)
				{
					_listHistory.get_Item(j).RefreshInfo(_listMessage.get_Item(j));
					GLMisc.SetActive(_listHistory.get_Item(j).gameObject, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(_listHistory.get_Item(j).gameObject, in_enable: false);
				}
			}
		}
		GLMisc.SetActive(uiGrid_message.gameObject, !_fold);
		uiGrid_message.Reposition();
		uiSprite_arrow.gameObject.transform.localEulerAngles = (_fold ? Vector3.zero : _ARROW_UNFOLD);
	}
}
