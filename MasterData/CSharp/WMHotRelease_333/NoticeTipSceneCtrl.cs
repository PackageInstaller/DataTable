using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class NoticeTipSceneCtrl : WMBaseDialog
{
	public RawImage Mask;

	public GameObject Group;

	public Text ContentText;

	public Text TitleText;

	private List<NoticeInfoItemCtrl> _infoItemList = new List<NoticeInfoItemCtrl>();

	public static NoticeTipSceneCtrl GetDialog(string content)
	{
		NoticeTipSceneCtrl noticeTipSceneCtrl = LogicUtils.AddChild<NoticeTipSceneCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Notice/NoticeTipScene", -1, string.Empty);
		Common.InitFullRect(noticeTipSceneCtrl.transform);
		noticeTipSceneCtrl.Init(content);
		return noticeTipSceneCtrl;
	}

	public void Init(string content)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		string[] array = Regex.Split(content, "\\*\\*");
		if (array.Length == 2)
		{
			TitleText.text = array[0];
			ContentText.text = array[1];
		}
		ContentText.rectTransform.sizeDelta = new Vector2(ContentText.rectTransform.sizeDelta.x, ContentText.preferredHeight + 1f);
	}

	public void OnClickClose()
	{
		HideDialog();
	}
}
