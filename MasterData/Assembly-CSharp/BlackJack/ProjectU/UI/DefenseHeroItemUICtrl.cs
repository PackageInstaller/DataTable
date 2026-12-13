using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DefenseHeroItemUICtrl : UIControllerBase
{
	private StarGroupUICtrl m_starGroupUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_itemState;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImg;

	[AutoBind("./JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobImg;

	[AutoBind("./GradeImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_startGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_startGroup != null)
		{
			m_starGroupUICtrl = GameObjectUtility.AddControllerToGameObject<StarGroupUICtrl>(m_startGroup);
		}
	}

	public void SetInfo(bool _1, int _1, int _1, int _1, string _1 = null)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("characterInfo is null:" + _1);
			return;
		}
		if (_1)
		{
			if (GameStaticVar.gamePlayer._0024ayD(_1) is StaticActor staticActor)
			{
				m_levelText.SetTextSafely(staticActor._0024fbC());
				if (m_starGroupUICtrl != null)
				{
					m_starGroupUICtrl.UpdateStar(staticActor._0024FbC());
				}
			}
		}
		else
		{
			m_levelText.SetTextSafely(_1);
			if (m_starGroupUICtrl != null)
			{
				m_starGroupUICtrl.UpdateStar(_1);
			}
		}
		UIUtility.SetSmallHeadIcon(m_headImg, m_qualityImg, _1);
		string propertyPath = CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID);
		m_propertyImg.SetSpriteSafely(AssetUtility.GetSprite(propertyPath));
		string careerPath = CommonUtility.GetCareerPath(configDataCharacterInfo.Career);
		m_jobImg.SetSpriteSafely(AssetUtility.GetSprite(careerPath));
		if (m_itemState != null)
		{
			m_itemState.SetToUIStateExtra((!string.IsNullOrEmpty(_1)) ? _1 : "Normal");
		}
	}
}
