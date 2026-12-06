using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_Voice : DynamicListBase
{
	private static readonly int BG_HEIGHT_START = 17;

	private static readonly int BG_HEIGHT_INTERVAL = 90;

	private static readonly int BG_HEIGHT_MAX = 725;

	public UI2DSprite uiSprite_voiceBg;

	private ArchiveModel _model;

	private List<GameData_CharacterVoice> _listVoice;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().ReferModel<ArchiveModel>();
		_listVoice = _model.Voices;
		InitList(_listVoice.Count);
	}

	public void ResetDList()
	{
		if (_model != null && _model.CurrentBuddy != null)
		{
			_listVoice = _model.Voices;
			ResetList(_listVoice.Count);
			uiSprite_voiceBg.height = Mathf.Min(BG_HEIGHT_START + _listVoice.Count * BG_HEIGHT_INTERVAL, BG_HEIGHT_MAX);
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_voice uIComponent_voice = gameObject.GetComponent<UIComponent_voice>();
			if (uIComponent_voice == null)
			{
				uIComponent_voice = gameObject.AddComponent<UIComponent_voice>();
			}
			int num = startData + i;
			if (num >= 0 && num < _listVoice.Count)
			{
				GameData_CharacterVoice gameData_CharacterVoice = _listVoice.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_voice.RefreshData(gameData_CharacterVoice, _model.CurrentBuddy, _model.Voice != null && _model.Voice == gameData_CharacterVoice);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
