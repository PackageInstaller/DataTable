using CSnap.Setting;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class SkinLabelItemView : AUIItemView
{
	[SerializeField]
	private GameObject goComplete;

	[SerializeField]
	private GameObject goSmall;

	[SerializeField]
	private UITextMeshPro txtTitle_En;

	[SerializeField]
	private UITextMeshPro txtTitle_Else;

	[SerializeField]
	private UITextMeshPro txtTitle_ELse_Bg;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void SetShowType(EItemLabelType type, SkinQualityLabel tbLabelCfg)
	{
		UIUtils.SetActive(goComplete, type == EItemLabelType.All || type == EItemLabelType.Complete);
		UIUtils.SetActive(goSmall, type == EItemLabelType.All || type == EItemLabelType.Small);
		bool flag = RuntimeSetting<LocalizationSetting>.inst.languageSelectType == "en";
		UIUtils.SetActive(txtTitle_En.gameObject, flag);
		UIUtils.SetActive(txtTitle_Else.gameObject, !flag);
		txtTitle_En?.SetTBText(tbLabelCfg.Name);
		txtTitle_Else?.SetTBText(tbLabelCfg.Name);
		txtTitle_ELse_Bg?.SetTBText(tbLabelCfg.Name);
	}
}
