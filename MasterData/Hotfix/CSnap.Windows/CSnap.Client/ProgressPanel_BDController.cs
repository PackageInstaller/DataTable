using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ProgressPanel_BDController : ProgressPanel_Controllers
{
	[Header("完成状态Logo")]
	public GameObject logo;

	[Header("当前状态Logo")]
	public GameObject strengthenLogo;

	private string finishSpritPath = "Assets/GameRes/UI/Battle/Atlas/main/battle_bar_pve1.png";

	public override void SetPosition(uint value)
	{
		float num = (float)value * 1f / 1000f;
		float num2 = 630f * num;
		RectTransform component = GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(-315f + num2, component.anchoredPosition.y);
	}

	public override void SetFinish()
	{
		logo.GetComponent<Image>().sprite = AssetFacade4Battle.LoadSprite(finishSpritPath);
		SetNormal();
	}

	public override void SetCurrent()
	{
		strengthenLogo.SetActive(value: true);
	}

	public override void SetNormal()
	{
		strengthenLogo.SetActive(value: false);
	}
}
