using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_dispatch : UIComponentBase
{
	private static readonly string DISPATCH_BG = "DispatchBg";

	private static readonly int TEAMMATE_MAX = 5;

	public UIWidget uiWidget_content;

	[Header("派遣稀有度")]
	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_rarityBg;

	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	public UIGrid uiGrid_star;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	[Header("队员")]
	public GameObject uiObj_team;

	public UIGrid uiGrid_team;

	public GameObject[] arrObj_buddy = new GameObject[TEAMMATE_MAX];

	public UI2DSprite[] arrSprite_buddy = new UI2DSprite[TEAMMATE_MAX];

	[Header("时间")]
	public GameObject uiObj_time;

	public UILabel uiLabel_time;

	[Header("已完成")]
	public GameObject uiObj_finish;

	[Header("已完成")]
	public Animation anim;

	private Action<CompDispatch> _click;

	private CompDispatch _data = CompDispatch.Default;

	public override void Reset()
	{
		_click = null;
		_data = CompDispatch.Default;
	}

	public override void Update()
	{
		base.Update();
		if (_data.Valid())
		{
			RefreshTime(_data.Team, _data.Rest);
		}
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_data.Valid())
		{
			_click?.Invoke(_data);
		}
	}

	public void RefreshData(CompDispatch data, Action<CompDispatch> click)
	{
		if (data.Valid())
		{
			_data = data;
			_click = click;
			RefreshType(data);
			RefreshBuddy(data.Team);
			RefreshRarity(data);
			RefreshTime(data.Team, data.Rest);
			RefreshSeat(data.Seat);
		}
	}

	public void PlayHide()
	{
		uiWidget_content.alpha = 0f;
	}

	public void PlayShow()
	{
		if (anim != null)
		{
			anim.Play();
		}
		else
		{
			uiWidget_content.alpha = 1f;
		}
	}

	private void RefreshType(CompDispatch data)
	{
		if (data.Dispatch != null)
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.Dispatch.type);
		}
		else if (data.Team != null && data.Team.Count > 0)
		{
			GameData_Item characterItemShard = DataMisc.GetCharacterItemShard(data.Team.get_Item(0).ID);
			if (characterItemShard != null)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(characterItemShard.icon);
			}
			else
			{
				uiSprite_icon.sprite2D = null;
			}
		}
		else
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.DispatchCharacter.type);
		}
	}

	private void RefreshBuddy(List<Buddy> listBuddy)
	{
		if (listBuddy != null && listBuddy.Count > 0)
		{
			GLMisc.SetActive(uiObj_team, in_enable: true);
			GLMisc.SetActive(uiSprite_rarity.gameObject, in_enable: true);
			GLMisc.SetActive(uiObj_time, in_enable: true);
			for (int i = 0; i < TEAMMATE_MAX; i++)
			{
				if (i < listBuddy.Count && listBuddy.get_Item(i) != null)
				{
					GLMisc.SetActive(arrObj_buddy[i], in_enable: true);
					arrSprite_buddy[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(listBuddy.get_Item(i).BindChar.Data.icon);
				}
				else
				{
					GLMisc.SetActive(arrObj_buddy[i], in_enable: false);
					arrSprite_buddy[i].sprite2D = null;
				}
			}
			uiGrid_team.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_team, in_enable: false);
			GLMisc.SetActive(uiSprite_rarity.gameObject, in_enable: false);
			GLMisc.SetActive(uiObj_time, in_enable: false);
		}
	}

	private void RefreshRarity(CompDispatch data)
	{
		int num = 1;
		num = ((data.Dispatch == null) ? data.DispatchCharacter.rare : data.Dispatch.rare);
		uiSprite_rarity.color = CommonColor.GetRarity(num);
		uiSprite_rarityBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Dispatch.GetSprite(DISPATCH_BG + num);
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i], i < num);
		}
		uiGrid_star.Reposition();
	}

	private void RefreshTime(List<Buddy> listBuddy, long seconds)
	{
		if (seconds <= 0)
		{
			if (listBuddy != null && listBuddy.Count > 0)
			{
				GLMisc.SetActive(uiObj_finish, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_finish, in_enable: false);
			}
			GLMisc.SetActive(uiObj_time, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_finish, in_enable: false);
		GLMisc.SetActive(uiObj_time, in_enable: true);
		TimeSpan span = TimeSpan.FromSeconds(seconds);
		if (span.Seconds > 0)
		{
			span += TimeSpan.FromMinutes(1.0);
		}
		uiLabel_time.text = GLMisc.FormatTime(span);
	}

	private void RefreshSeat(GameData_DispatchSeat seatData)
	{
		if (seatData != null)
		{
			string[] array = seatData.seat.Split(';');
			if (array.Length >= 2)
			{
				float.TryParse(array[0], out var result);
				float.TryParse(array[1], out var result2);
				Vector3 localPosition = gameObject.transform.localPosition;
				localPosition.x = result;
				localPosition.y = result2;
				gameObject.transform.localPosition = localPosition;
			}
		}
	}
}
