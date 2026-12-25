using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultMoziItemIconUIController : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateCoreView(int p1)
	{
		ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p1);
		if (configDataMoziCoreUnit != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziCoreUnit.Icon);
			m_iconImage.enabled = true;
		}
		else
		{
			m_iconImage.enabled = false;
		}
	}

	public void UpdateUnitView(int p1)
	{
		ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(p1);
		if (configDataMoziSkillUnit != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziSkillUnit.Icon);
			m_iconImage.enabled = true;
		}
		else
		{
			m_iconImage.enabled = false;
		}
	}
}
