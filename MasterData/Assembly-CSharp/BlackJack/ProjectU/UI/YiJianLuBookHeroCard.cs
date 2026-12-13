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
		m_redPoint.SetActiveSafely(_1: false);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetSelectState(bool _1)
	{
		m_imgSelect.SetActiveSafely(_1);
	}

	public void Inflate(ConfigDataSwordCompetitionCharacterInfo _1)
	{
		Data = _1;
		m_imgHead.SetSpriteSafely(AssetUtility.GetSprite(_1.HeadImage));
		RefreshRedPoint();
	}

	public void RefreshRedPoint()
	{
		if (Data == null || Data.SwordAchievements.IsNullOrEmpty())
		{
			m_redPoint.SetActiveSafely(_1: false);
			return;
		}
		bool flag = Data.SwordAchievements.Any((int num) => GameStaticVar.gamePlayer._0024mxD(num)?._0024tHe() ?? false);
		m_redPoint.SetActiveSafely(flag);
	}
}
