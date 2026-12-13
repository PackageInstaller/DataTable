using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class DialogCharUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_charUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_actorWrap;

	[AutoBind("./CharImg", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActor m_flatActor;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorWrap.Init(m_flatActor);
		SetToUIStateExtra(false, true);
	}

	public void UpdateCharImageType(int _1)
	{
		switch (_1)
		{
		case 1:
			m_actorWrap.SetIsHalf();
			break;
		case 2:
			m_actorWrap.SetIsBust();
			break;
		}
	}

	public void UpdateCharImage(int _1, int _1, bool _1)
	{
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1);
		if (configDataCharacterPicture != null)
		{
			m_actorWrap.SetActor(configDataCharacterPicture.ID, (_1 == 1) ? EFlatActorRootType.DialogSmall : EFlatActorRootType.DialogLarge, EFlatActorResourceType.Picture);
		}
		m_actorWrap.UpdateSpineBlur(_1);
	}

	public void UpdateCharImageColor(bool _1)
	{
		if (_1)
		{
			m_actorWrap.SetNormalColor();
		}
		else
		{
			m_actorWrap.SetDisableColor();
		}
	}

	public void UpdateCharEmotion(bool _1, string _1, string _1)
	{
		if (_1)
		{
			m_actorWrap.Play(_1, _1, 0.2f, _1: true);
		}
	}

	public void UpdateCharMonthAnimation(bool _1, int _1, bool _1)
	{
		if (_1)
		{
			m_actorWrap.StartMouthOpenClose(_1, _1);
		}
		else
		{
			m_actorWrap.StopMouthOpenClose();
		}
	}

	public UIPlayingEffectInfo GetCharUIPlayingInfo(bool _1, bool _1 = false, bool _1 = false)
	{
		return new UIPlayingEffectInfo(m_charUIState, _1 ? "In" : "Out", _1, _1);
	}

	public void SetToUIStateExtra(bool _1, bool _1 = false, bool _1 = false)
	{
		m_charUIState.SetToUIStateExtra(_1 ? "In" : "Out", _1, _1);
	}

	public void ClearFlatActorWrap()
	{
		m_actorWrap.ClearCachedRes();
	}
}
