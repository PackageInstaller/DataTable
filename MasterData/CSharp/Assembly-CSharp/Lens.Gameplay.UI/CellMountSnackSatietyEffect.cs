using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMountSnackSatietyEffect : UIModule
{
	protected const string GB_SELECT = "gb_select";

	protected const string TXT_HINT = "txt_hint";

	protected const string GB_NORMAL_HIT = "gb_normalHit";

	protected const string TXT_SELECT_HINT = "txt_selectHint";

	protected GameObjectBinderWrapBool m_gbSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHint;

	protected GameObjectBinderWrapBool m_gbNormalHit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectHint;

	private CellSatietyEffectData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbSelect = new GameObjectBinderWrapBool("gb_select", bind);
		m_txtHint = new LTextMeshProUGUIBinderWrap<string>("txt_hint", bind);
		m_gbNormalHit = new GameObjectBinderWrapBool("gb_normalHit", bind);
		m_txtSelectHint = new LTextMeshProUGUIBinderWrap<string>("txt_selectHint", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetData(CellSatietyEffectData data)
	{
		m_data = data;
		_Refresh();
	}

	private void _Refresh()
	{
		if (m_data != null)
		{
			if (m_data.IsPetSatiety)
			{
				_RefreshPetSatiety();
			}
			else
			{
				_RefreshHeroSatiety();
			}
		}
	}

	private void _RefreshPetSatiety()
	{
		m_gbSelect.Value = false;
		m_gbNormalHit.Value = true;
		string petSatietyHintText = GetPetSatietyHintText(m_data.CellId);
		m_txtHint.Value = petSatietyHintText;
		m_txtSelectHint.Value = petSatietyHintText;
	}

	private void _RefreshHeroSatiety()
	{
	}

	private string GetPetSatietyHintText(int cfgId)
	{
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("PET_SATIETY_MAX_VALUE", 100);
		TDCommonPetSatiety data = TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetData(cfgId);
		if (data != null)
		{
			using Dictionary<int, int>.Enumerator enumerator = data.satiety.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				float num = 1f * (float)current.Key / 10000f;
				float num2 = 1f * (float)current.Value / 10000f;
				string valueOrDefault = DataConst.SatietyColor.GetValueOrDefault(cfgId, "#ffffff");
				string arg = GameUtil.FillColor($"{Mathf.FloorToInt(num * (float)dataByDefaultInt)}-{Mathf.FloorToInt(num2 * (float)dataByDefaultInt)}", valueOrDefault);
				int arg2 = Mathf.FloorToInt((float)data.move_speed_sp / 100f);
				if (m_data.HasSelect && num <= m_data.Satiety && num2 >= m_data.Satiety)
				{
					m_gbSelect.Value = true;
					m_gbNormalHit.Value = false;
				}
				return TDWordsTable.Get("ui_cellHealingHint_02", arg, arg2);
			}
		}
		return string.Empty;
	}

	private string GetHeroSatietyHintText(int cfgId)
	{
		return string.Empty;
	}
}
