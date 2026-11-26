using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleScanPetTip : UIModule
{
	private const string BIND_ACTIVE_CONTENT = "active_content";

	private const string BIND_IMG_SCAN_LENS_ICON = "img_scanLensIcon";

	private const string BIND_TXT_TIP_INFO = "txt_tipInfo";

	private const string BIND_TXT_NUM = "txt_num";

	private static readonly int[] LensItemIds = new int[3] { 1800001, 1800002, 1800003 };

	private Animation m_anim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
	}

	public override void Created()
	{
	}

	public void ShowTip(int lensLevel)
	{
		if (lensLevel <= 0 || lensLevel > LensItemIds.Length)
		{
			HideTip();
			return;
		}
		int num = LensItemIds[lensLevel - 1];
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num);
		if (data == null)
		{
			HideTip();
			return;
		}
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(num);
		bind.SetBool("active_content", val: true);
		bind.SetString("img_scanLensIcon", GetFirstIcon(data));
		bind.SetString("txt_tipInfo", TDWordsTable.Get("notice_lens_working", data.name.value));
		bind.SetString("txt_num", itemNumByItemId.ToString());
	}

	public void HideTip()
	{
		bind.SetBool("active_content", val: false);
	}

	public void PlayHide()
	{
		m_anim?.Play("anim_scanpet_hide");
	}

	private static string GetFirstIcon(TDCommonItem cfg)
	{
		if (cfg.icon == null || cfg.icon.Length == 0)
		{
			return string.Empty;
		}
		return cfg.icon[0];
	}
}
