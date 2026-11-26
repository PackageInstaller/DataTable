using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_ImageSet : ModuleSetItemBase
{
	private const string IMG_PREVIEW1 = "imgPreview1";

	private const string IMG_PREVIEW2 = "imgPreview2";

	private const string IMG_PREVIEW3 = "imgPreview3";

	private LImage m_imgPreview1;

	private LImage m_imgPreview2;

	private LImage m_imgPreview3;

	private Material m1;

	private Material m2;

	private Material m3;

	private LayoutElement m_imgPreview1Layout;

	private LayoutElement m_imgPreview2Layout;

	private LayoutElement m_imgPreview3Layout;

	private float widthForPc = 480f;

	private float heightForPc = 270f;

	private float widthForMobile = 384f;

	private float heightForMobile = 216f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPreview1 = bind.GetComponent<LImage>("imgPreview1");
		m_imgPreview2 = bind.GetComponent<LImage>("imgPreview2");
		m_imgPreview3 = bind.GetComponent<LImage>("imgPreview3");
	}

	public override void Created()
	{
		base.Created();
		m1 = m_imgPreview1.material;
		m2 = m_imgPreview2.material;
		m3 = m_imgPreview3.material;
		m_imgPreview1Layout = m_imgPreview1.GetComponent<LayoutElement>();
		m_imgPreview2Layout = m_imgPreview2.GetComponent<LayoutElement>();
		m_imgPreview3Layout = m_imgPreview3.GetComponent<LayoutElement>();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void InitShow()
	{
	}

	public override void RefreshShow()
	{
		int valueOrTemp = GameSettingManager.GetSettingData<SettingItem_Bright>(SettingType.Bright).GetValueOrTemp();
		int valueOrTemp2 = GameSettingManager.GetSettingData<SettingItem_Saturation>(SettingType.Saturation).GetValueOrTemp();
		int valueOrTemp3 = GameSettingManager.GetSettingData<SettingItem_Contrast>(SettingType.Contrast).GetValueOrTemp();
		RefreshBright(valueOrTemp);
		RefreshSaturation(valueOrTemp2);
		RefreshContrast(valueOrTemp3);
		RefreshWH();
	}

	private void RefreshBright(float v)
	{
		v = ((!(v <= 50f)) ? (0.036f * v - 0.8f) : (0.012f * v + 0.4f));
		m1.SetFloat("_Brightness", v);
		m2.SetFloat("_Brightness", v);
		m3.SetFloat("_Brightness", v);
	}

	private void RefreshSaturation(float v)
	{
		v = ((!(v <= 50f)) ? (0.008f * v + 0.6f) : (0.012f * v + 0.4f));
		m1.SetFloat("_Saturation", v);
		m2.SetFloat("_Saturation", v);
		m3.SetFloat("_Saturation", v);
	}

	private void RefreshContrast(float v)
	{
		v = 0.004f * v + 0.8f;
		m1.SetFloat("_Contrast", v);
		m2.SetFloat("_Contrast", v);
		m3.SetFloat("_Contrast", v);
	}

	private void RefreshWH()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_imgPreview1Layout.preferredWidth = widthForMobile;
			m_imgPreview1Layout.preferredHeight = heightForMobile;
			m_imgPreview2Layout.preferredWidth = widthForMobile;
			m_imgPreview2Layout.preferredHeight = heightForMobile;
			m_imgPreview3Layout.preferredWidth = widthForMobile;
			m_imgPreview3Layout.preferredHeight = heightForMobile;
		}
		else
		{
			m_imgPreview1Layout.preferredWidth = widthForPc;
			m_imgPreview1Layout.preferredHeight = heightForPc;
			m_imgPreview2Layout.preferredWidth = widthForPc;
			m_imgPreview2Layout.preferredHeight = heightForPc;
			m_imgPreview3Layout.preferredWidth = widthForPc;
			m_imgPreview3Layout.preferredHeight = heightForPc;
		}
	}
}
