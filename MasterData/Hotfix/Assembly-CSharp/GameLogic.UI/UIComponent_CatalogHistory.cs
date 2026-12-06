using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_CatalogHistory : UIComponentBase
{
	private static readonly string LOCK_TEXTURE_BG = "Unlock";

	public UIWidget uiWidget_content;

	public Animation uiAnim_content;

	public GameObject uiObj_tag;

	public UILabel uiLabel_tag;

	public UI2DSprite uiSprite_bg;

	public UILabel uiLabel_time;

	public UILabel uiLabel_desc;

	public GameObject uiObj_next;

	private GameData_CatalogHistory _data;

	private bool _unlock = true;

	public override void Reset()
	{
		_data = null;
		_unlock = true;
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_data != null && _unlock)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogHistory_OpenDetail>()?.Invoke(_data);
		}
	}

	public void RefreshData(GameData_CatalogHistory data, bool next)
	{
		if (data == null)
		{
			return;
		}
		_data = data;
		_unlock = CheckUnlock(data);
		if (_unlock)
		{
			if (string.IsNullOrEmpty(data.tag))
			{
				GLMisc.SetActive(uiObj_tag, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_tag, in_enable: true);
				uiLabel_tag.text = data.tag;
			}
			uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogHistory.GetSprite(data.texture);
			uiLabel_time.text = data.time;
			(string, bool) subString = GLMisc.GetSubString(data.des, 40);
			if (subString.Item2)
			{
				uiLabel_desc.text = subString.Item1 + "...";
			}
			else
			{
				uiLabel_desc.text = subString.Item1;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_tag, in_enable: false);
			uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogHistory.GetSprite(LOCK_TEXTURE_BG);
			uiLabel_time.text = "？？？";
			uiLabel_desc.text = "？？？？？？";
		}
		GLMisc.SetActive(uiObj_next, next);
	}

	public void PlayShow()
	{
		uiAnim_content.Play();
	}

	public void PlayHide()
	{
		uiWidget_content.alpha = 0f;
	}

	private bool CheckUnlock(GameData_CatalogHistory data)
	{
		if (data == null || string.IsNullOrEmpty(data.cond))
		{
			return true;
		}
		bool result = true;
		string[] array = data.cond.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result2);
			int.TryParse(array[1], out var result3);
			switch (result2)
			{
			case 1:
				if (Singleton<PlayerManager>.Get().Master.Level < result3)
				{
					result = false;
				}
				break;
			case 2:
				result = Singleton<DungeonDataManager>.Get().IsDungeonPassed(result3);
				break;
			}
		}
		return result;
	}
}
