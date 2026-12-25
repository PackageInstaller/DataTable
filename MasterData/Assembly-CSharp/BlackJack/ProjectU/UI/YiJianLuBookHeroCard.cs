using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuBookHeroCard : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHead;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgSelect;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint;

	public ConfigDataSwordCompetitionCharacterInfo Data { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_redPoint.SetActiveSafely(p2: false);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetSelectState(bool p1)
	{
		m_imgSelect.SetActiveSafely(p1);
	}

	public void Inflate(ConfigDataSwordCompetitionCharacterInfo p1)
	{
		Data = p1;
		m_imgHead.SetSpriteSafely(AssetUtility.GetSprite(p1.HeadImage));
		RefreshRedPoint();
	}

	public void RefreshRedPoint()
	{
		if (Data == null || Data.SwordAchievements.IsNullOrEmpty())
		{
			m_redPoint.SetActiveSafely(p2: false);
			return;
		}
		bool p = Data.SwordAchievements.Any((int p2) => GameStaticVar.gamePlayer._0024oyD(p2)?._0024ije() ?? false);
		m_redPoint.SetActiveSafely(p);
	}
}
