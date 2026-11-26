using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellBondBar : UIModule
{
	protected const string FILL_UP = "fill_up";

	protected const string FILL_ADD = "fill_add";

	protected const string FILL_CUR = "fill_cur";

	protected const string GO_UP = "go_up";

	protected const string GO_ADD = "go_add";

	protected const string GO_ARROW = "go_arrow";

	protected LImageBinderWrapFloat m_fillUp;

	protected LImageBinderWrapFloat m_fillAdd;

	protected LImageBinderWrapFloat m_fillCur;

	protected GameObjectBinderWrapBool m_goUp;

	protected GameObjectBinderWrapBool m_goAdd;

	protected GameObjectBinderWrapBool m_goArrow;

	public int BondMax { get; set; }

	public bool IsMax => m_fillCur.Value == 1f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_fillUp = new LImageBinderWrapFloat("fill_up", bind);
		m_fillAdd = new LImageBinderWrapFloat("fill_add", bind);
		m_fillCur = new LImageBinderWrapFloat("fill_cur", bind);
		m_goUp = new GameObjectBinderWrapBool("go_up", bind);
		m_goAdd = new GameObjectBinderWrapBool("go_add", bind);
		m_goArrow = new GameObjectBinderWrapBool("go_arrow", bind);
	}

	public override void Created()
	{
	}

	public void SetAssist(int assistID, int addValue)
	{
		CulAssistCharData value;
		if (BondMax == 0)
		{
			m_fillCur.Value = 0f;
			m_fillAdd.Value = 0f;
			m_fillUp.Value = 0f;
			m_goAdd.Value = false;
			m_goUp.Value = false;
		}
		else if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out value))
		{
			m_fillCur.Value = 0f;
			m_fillAdd.Value = 0f;
			m_fillUp.Value = 0f;
			m_goAdd.Value = false;
			m_goUp.Value = false;
		}
		else if (value.level >= BondMax)
		{
			m_fillCur.Value = 1f;
			m_fillAdd.Value = 0f;
			m_fillUp.Value = 0f;
			m_goAdd.Value = false;
			m_goUp.Value = false;
		}
		else
		{
			SetAssistValue(value, addValue);
		}
	}

	public void SetAssistEndBook(CulAssistCharData assistCharData)
	{
		SetAssistValue(assistCharData);
	}

	public void PrepareLevelUpAnimation()
	{
		m_goAdd.Value = true;
		m_goUp.Value = true;
		m_goArrow.Value = false;
	}

	private void SetAssistValue(CulAssistCharData assistCharData, int addValue = 0)
	{
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, assistCharData.level - 1);
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, assistCharData.level);
		int num = ((data != null) ? data.needPoints : 0);
		int num2 = ((data2 != null) ? data2.needPoints : 0);
		float a = Mathf.Clamp01((float)assistCharData.level / (float)BondMax);
		float b = Mathf.Clamp01((float)(assistCharData.level + 1) / (float)BondMax);
		float t = ((num2 > num) ? Mathf.Clamp01((float)(assistCharData.value - num) / (float)(num2 - num)) : 0f);
		float value = Mathf.Lerp(a, b, t);
		m_fillCur.Value = value;
		m_fillAdd.Value = 0f;
		m_fillUp.Value = 0f;
		m_goAdd.Value = false;
		m_goUp.Value = false;
		m_goArrow.Value = addValue > 0;
		if (addValue <= 0 || data2 == null)
		{
			return;
		}
		int num3 = assistCharData.value + addValue;
		int i;
		for (i = assistCharData.level; i < BondMax; i++)
		{
			TDGameEventsCulAssistlevel data3 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, i);
			if (data3 == null || num3 < data3.needPoints)
			{
				break;
			}
		}
		float value2;
		if (i >= BondMax)
		{
			value2 = 1f;
		}
		else
		{
			TDGameEventsCulAssistlevel data4 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, i - 1);
			TDGameEventsCulAssistlevel data5 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, i);
			int num4 = ((data4 != null) ? data4.needPoints : 0);
			int num5 = ((data5 != null) ? data5.needPoints : 0);
			float a2 = Mathf.Clamp01((float)i / (float)BondMax);
			float b2 = Mathf.Clamp01((float)(i + 1) / (float)BondMax);
			float t2 = ((num5 > num4) ? Mathf.Clamp01((float)(num3 - num4) / (float)(num5 - num4)) : 0f);
			value2 = Mathf.Lerp(a2, b2, t2);
		}
		value2 = Mathf.Clamp01(value2);
		if (i > assistCharData.level)
		{
			m_fillUp.Value = value2;
			m_goUp.Value = value2 > 0f;
		}
		else
		{
			m_fillAdd.Value = value2;
			m_goAdd.Value = value2 > 0f;
		}
	}
}
