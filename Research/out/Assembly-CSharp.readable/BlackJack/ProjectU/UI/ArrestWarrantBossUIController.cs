using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantBossUIController : UIControllerBase
{
	[AutoBind("./MoneyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moneyText;

	[AutoBind("./Done", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_doneObj;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headNormalImage;

	[AutoBind("./CharImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headGreyImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetInfo(List<BattleResultDataCollection.EnemyResultInfo> p1)
	{
		if (p1.Count == 0)
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		this.SetActiveSafely(p2: true);
		BattleResultDataCollection.EnemyResultInfo enemyResultInfo = p1.get_Item(0);
		Sprite sprite = AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(enemyResultInfo.charId).GetCharacterHeadIconPath());
		m_headNormalImage.enabled = enemyResultInfo.count > 0;
		m_headGreyImage.enabled = enemyResultInfo.count == 0;
		m_headNormalImage.sprite = sprite;
		m_headGreyImage.sprite = sprite;
		m_doneObj.SetActiveSafely(enemyResultInfo.count > 0);
		m_moneyText.text = (enemyResultInfo.perMoney * enemyResultInfo.count).ToString();
	}
}
