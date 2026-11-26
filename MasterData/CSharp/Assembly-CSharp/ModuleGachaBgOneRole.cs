using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;

public class ModuleGachaBgOneRole : ModuleGachaBg
{
	protected const string PAINTER = "painter";

	protected LPaintingScaler m_painter;

	private Vector3 painterScale = Vector3.one;

	public override void BindComponent()
	{
		base.BindComponent();
		m_painter = bind.GetComponent<LPaintingScaler>("painter");
		m_imgBg = bind.GetComponent<LImage>("img_Bg");
		m_imgBlack = bind.GetComponent<LImage>("img_Black");
		m_imgWhite = bind.GetComponent<LImage>("img_White");
		m_imgRole = bind.GetComponent<LImage>("img_Role");
	}

	public override void Created()
	{
		base.Created();
		painterScale = m_painter.transform.localScale;
	}

	public override void SetData(int poolId)
	{
		base.SetData(poolId);
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (!(m_painter != null))
		{
			return;
		}
		if (data != null)
		{
			string text = "Spine/Gacha/pre_spi_pre_gacha_" + data.resourcenamekey + ".prefab";
			if (AzurAssets.CheckLocationValid(text))
			{
				m_painter.LoadPainting(text);
			}
			else
			{
				MJLog.LogError("Gacha painting not found:{0} ", text);
			}
		}
		else
		{
			MJLog.LogError("Gacha pool not found:{0} ", poolId);
		}
		float num = (float)Screen.width / (float)Screen.height;
		m_painter.transform.localScale = ((num <= 1.3333334f) ? (painterScale * 1.25f) : painterScale);
	}
}
