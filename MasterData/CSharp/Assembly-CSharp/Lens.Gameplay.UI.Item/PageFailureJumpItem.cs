using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI.Item;

public class PageFailureJumpItem : UIModule
{
	private const string IMAGE_ICON = "ImageIcon";

	private const string TEXT_ICON = "TextIcon";

	private const string BTN_CLICK = "BtnClick";

	private LImageBinderWrap<string> m_imageIcon;

	private LTextMeshProUGUIBinderWrap<string> m_textIcon;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private TDFightLoseJump m_config;

	private bool m_canJump;

	private Action<int> m_onClickLog;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imageIcon = new LImageBinderWrap<string>("ImageIcon", bind);
		m_textIcon = new LTextMeshProUGUIBinderWrap<string>("TextIcon", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("BtnClick", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnClick;
	}

	public void SetCellID(int id, bool canJum)
	{
		m_config = TDBaseTable<TDFightLoseJumpTable, TDFightLoseJump, int>.GetData(id);
		m_canJump = canJum;
		if (m_config == null)
		{
			MJLog.LogError("跳转配置不存在，请检查结算配置");
			return;
		}
		bind.SetString("ImageIcon", m_config.resource[0]);
		bind.SetString("TextIcon", m_config.name.ToString());
	}

	public void SetClickLogCallback(Action<int> onClickLog)
	{
		m_onClickLog = onClickLog;
	}

	private void OnClick()
	{
		if (!m_canJump)
		{
			return;
		}
		m_onClickLog?.Invoke(m_config.common_jump);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("failure_jump", value: true);
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(m_config.id);
		if (data.page == "pageFormationMain" || data.page == "pagePetDuelMain")
		{
			luaTable.Set("dontBack2RootWhenClose", value: true);
		}
		if (data.page == "pagePetDuelMain")
		{
			luaTable.Set("saveAndStay", value: true);
		}
		if (data.page == "pagePetBox")
		{
			ulong uUID = (AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl(isMainHero: true).entity.data as Lens.Gameplay.Modules.BigWorld.HeroData).UUID;
			ulong num = AzurWorld.heroMgr.GetHeroPetGuid(uUID);
			if (num == 0L)
			{
				Dictionary<int, FormationHero> formationHeroes = AzurWorld.playerMgr.myPlayerData.formationHeroes;
				for (int i = 0; i < formationHeroes.Count; i++)
				{
					formationHeroes.TryGetValue(i, out var value);
					if (value != null && value.petEntityId != 0)
					{
						num = ((EntityManager.GetPetEntity(value.petEntityId).entity as PetEntity)?.data?.UUID).GetValueOrDefault();
						break;
					}
				}
			}
			luaTable["defaultPetGuid"] = num;
		}
		AzurWorld.JumpMgr.JumpTo(m_config.common_jump, luaTable, ignoreProxyType: true);
	}
}
