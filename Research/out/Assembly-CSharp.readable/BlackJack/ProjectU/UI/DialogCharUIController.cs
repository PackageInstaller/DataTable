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
		SetToUIStateExtra(p1: false, p2: true);
	}

	public void UpdateCharImageType(int p1)
	{
		switch (p1)
		{
		case 1:
			m_actorWrap.SetIsHalf();
			break;
		case 2:
			m_actorWrap.SetIsBust();
			break;
		}
	}

	public void UpdateCharImage(int p1, int p2, bool p3)
	{
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p1);
		if (configDataCharacterPicture != null)
		{
			m_actorWrap.SetActor(configDataCharacterPicture.ID, (p2 == 1) ? EFlatActorRootType.DialogSmall : EFlatActorRootType.DialogLarge, EFlatActorResourceType.Picture);
		}
		m_actorWrap.UpdateSpineBlur(p3);
	}

	public void UpdateCharImageColor(bool p1)
	{
		if (p1)
		{
			m_actorWrap.SetNormalColor();
		}
		else
		{
			m_actorWrap.SetDisableColor();
		}
	}

	public void UpdateCharEmotion(bool p1, string p2, string p3)
	{
		if (p1)
		{
			m_actorWrap.Play(p2, p3, 0.2f, p4: true);
		}
	}

	public void UpdateCharMonthAnimation(bool p1, int p2, bool p3)
	{
		if (p1)
		{
			m_actorWrap.StartMouthOpenClose(p2, p3);
		}
		else
		{
			m_actorWrap.StopMouthOpenClose();
		}
	}

	public UIPlayingEffectInfo GetCharUIPlayingInfo(bool p1, bool p2 = false, bool p3 = false)
	{
		return new UIPlayingEffectInfo(m_charUIState, p1 ? "In" : "Out", p2, p3);
	}

	public void SetToUIStateExtra(bool p1, bool p2 = false, bool p3 = false)
	{
		m_charUIState.SetToUIStateExtra(p1 ? "In" : "Out", p2, p3);
	}

	public void ClearFlatActorWrap()
	{
		m_actorWrap.ClearCachedRes();
	}
}
