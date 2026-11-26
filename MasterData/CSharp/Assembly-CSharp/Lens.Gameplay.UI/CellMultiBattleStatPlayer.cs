using System;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellMultiBattleStatPlayer : UIModule
{
	private LTextMeshProUGUI m_TxtPlayerName;

	private LTextMeshProUGUI m_TxtPlayerTag;

	private LImage m_ImgPlayerTagIcon;

	private LImage m_ImgPlayerTagColor;

	private GameObject m_GoMvp;

	private LList m_ListHero;

	private TableComponent<CellMultiBattleStatRow> m_RowTable;

	private const string AnimPlayerIn = "anim_CellMultiBattleStatPlayer_in";

	private Color m_ColorP1;

	private Color m_ColorP2;

	private Color m_ColorP3;

	private string m_BgPathP1;

	private string m_BgPathP2;

	private string m_BgPathP3;

	private BattleStatPlayerData m_Data;

	private float m_TotalHeroDamage;

	private float m_TotalHeroShield;

	private float m_TotalHeroHeal;

	private float m_TotalKiboDamage;

	private float m_TotalKiboShield;

	private float m_TotalKiboHeal;

	private void InitPlayerTagConfig()
	{
		ColorUtility.TryParseHtmlString("#384ba0", out m_ColorP1);
		ColorUtility.TryParseHtmlString("#c06d44", out m_ColorP2);
		ColorUtility.TryParseHtmlString("#42bf8e", out m_ColorP3);
		m_BgPathP1 = "UI/Texture/Crisiscrusade/tex_crisiscrusade_bg_14.png";
		m_BgPathP2 = "UI/Texture/Crisiscrusade/tex_crisiscrusade_bg_13.png";
		m_BgPathP3 = "UI/Texture/Crisiscrusade/tex_crisiscrusade_bg_15.png";
	}

	private Color GetPlayerTagColor(int playerIndex)
	{
		return playerIndex switch
		{
			1 => m_ColorP1, 
			2 => m_ColorP2, 
			3 => m_ColorP3, 
			_ => Color.white, 
		};
	}

	private string GetPlayerTagBgPath(int playerIndex)
	{
		return playerIndex switch
		{
			1 => m_BgPathP1, 
			2 => m_BgPathP2, 
			3 => m_BgPathP3, 
			_ => string.Empty, 
		};
	}

	public override void Created()
	{
		InitPlayerTagConfig();
		InitStaticUI();
		m_RowTable = AddComponent<TableComponent<CellMultiBattleStatRow>>();
		if (m_ListHero != null)
		{
			LList listHero = m_ListHero;
			listHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listHero.onAddHandler, new Action<GameObject, int, bool>(OnHeroRowAdd));
		}
		EnsureHeroLayout();
	}

	public override void Destroy()
	{
		ClearTimer();
		if (m_ListHero != null)
		{
			LList listHero = m_ListHero;
			listHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listHero.onAddHandler, new Action<GameObject, int, bool>(OnHeroRowAdd));
		}
		m_RowTable = null;
		ClearStaticUI();
		base.Destroy();
	}

	public void SetData(BattleStatPlayerData player, float totalHeroDamage, float totalHeroShield, float totalHeroHeal, float totalKiboDamage, float totalKiboShield, float totalKiboHeal)
	{
		m_Data = player;
		m_TotalHeroDamage = totalHeroDamage;
		m_TotalHeroShield = totalHeroShield;
		m_TotalHeroHeal = totalHeroHeal;
		m_TotalKiboDamage = totalKiboDamage;
		m_TotalKiboShield = totalKiboShield;
		m_TotalKiboHeal = totalKiboHeal;
		if (player == null)
		{
			if (m_ListHero != null)
			{
				m_ListHero.totalCount = 0;
				m_ListHero.ReloadData();
				RebuildHeroLayout();
			}
			return;
		}
		if (m_TxtPlayerName != null)
		{
			m_TxtPlayerName.text = player.playerName ?? string.Empty;
		}
		if (m_TxtPlayerTag != null)
		{
			m_TxtPlayerTag.text = player.playerIndex + "P";
		}
		if (m_ImgPlayerTagIcon != null)
		{
			string playerTagBgPath = GetPlayerTagBgPath(player.playerIndex);
			if (!string.IsNullOrEmpty(playerTagBgPath))
			{
				m_ImgPlayerTagIcon.LoadSprite(playerTagBgPath, isAtlas: false);
			}
		}
		if (m_ImgPlayerTagColor != null)
		{
			m_ImgPlayerTagColor.color = GetPlayerTagColor(player.playerIndex);
		}
		m_GoMvp?.SetActive(value: false);
		if (player.isMvp)
		{
			NewOrResetTimer("mvp_delay", (float _) =>
			{
				m_GoMvp?.SetActive(value: true);
				GameAudioManager.PlaySound("Play_SFX_System_UI_CrisisHunt_Result_MVP");
			}, 0.3f);
		}
		if (!(m_ListHero != null))
		{
			return;
		}
		foreach (CellMultiBattleStatRow item in m_RowTable)
		{
			item.ResetValueText();
		}
		m_ListHero.totalCount = ((player.Heroes != null) ? player.Heroes.Count : 0);
		m_ListHero.ReloadData();
		RebuildHeroLayout();
	}

	public static int GetHeroCount(BattleStatPlayerData player)
	{
		return (player?.Heroes?.Count).GetValueOrDefault();
	}

	private void OnHeroRowAdd(GameObject go, int index, bool isReload)
	{
		if (m_Data != null && m_Data.Heroes != null && index >= 0 && index < m_Data.Heroes.Count)
		{
			m_RowTable.Spawn(go, index).SetData(m_Data.Heroes.get_Item(index), m_Data.playerId, m_TotalHeroDamage, m_TotalHeroShield, m_TotalHeroHeal, m_TotalKiboDamage, m_TotalKiboShield, m_TotalKiboHeal);
		}
	}

	private void EnsureHeroLayout()
	{
		if (!(m_ListHero == null))
		{
			GameObject gameObject = m_ListHero.gameObject;
			if (gameObject.GetComponent<VerticalLayoutGroup>() == null)
			{
				gameObject.AddComponent<VerticalLayoutGroup>();
			}
		}
	}

	private void RebuildHeroLayout()
	{
		if (!(m_ListHero == null))
		{
			RectTransform rectTransform = m_ListHero.transform as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
	}

	private void InitStaticUI()
	{
		m_TxtPlayerName = bind.GetComponent<LTextMeshProUGUI>("txt_playerName");
		m_TxtPlayerTag = bind.GetComponent<LTextMeshProUGUI>("txt_playerTag");
		m_ImgPlayerTagIcon = bind.GetComponent<LImage>("img_playerTag_icon");
		m_ImgPlayerTagColor = bind.GetComponent<LImage>("img_playerTag_color");
		m_GoMvp = bind.GetComponent<RectTransform>("go_mvp")?.gameObject;
		m_ListHero = bind.GetComponent<LList>("list_hero");
		if (m_TxtPlayerName == null)
		{
			MJLog.LogError("CellMultiBattleStatPlayer miss txt_playerName {0}", gameObject.name);
		}
		if (m_ListHero == null)
		{
			MJLog.LogError("CellMultiBattleStatPlayer miss list_hero {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_TxtPlayerName = null;
		m_TxtPlayerTag = null;
		m_ImgPlayerTagIcon = null;
		m_ImgPlayerTagColor = null;
		m_GoMvp = null;
		m_ListHero = null;
	}
}
