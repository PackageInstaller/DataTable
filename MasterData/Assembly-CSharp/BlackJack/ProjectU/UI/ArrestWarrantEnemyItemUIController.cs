using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantEnemyItemUIController : UIControllerBase
{
	[AutoBind("./CharImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headGreyImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headNormalImage;

	[AutoBind("./CountText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetInfo(BattleResultDataCollection.EnemyResultInfo _1)
	{
		Sprite sprite = AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.charId).GetCharacterHeadIconPath());
		m_headGreyImage.sprite = sprite;
		m_headNormalImage.sprite = sprite;
		m_headGreyImage.enabled = false;
		m_headNormalImage.enabled = true;
		m_countText.text = _1.count.ToString();
	}
}
