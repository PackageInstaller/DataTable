using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapMarkerUIController : UIControllerBase
{
	private string m_portraitState = "CanAct";

	private bool m_hasModel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	public bool IsMoving { get; private set; }

	public Vector2 MoveDirection { get; private set; }

	public int GridId { get; private set; }

	public int DisplayOrder { get; private set; }

	public bool IsRepresentative { get; private set; }

	public void Refresh(int p1, int p2, int p3, bool p4, bool p5)
	{
		GridId = p2;
		DisplayOrder = p3;
		ref string portraitState = ref m_portraitState;
		string text;
		if (p5)
		{
			text = "Selected";
		}
		else
		{
			text = (p4 ? "CanAct" : "Exhausted");
		}
		portraitState = text;
		IsRepresentative = false;
		SetMovement(p1: false, Vector2.zero);
		m_portrait.SetSpriteSafely(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1).GetCharacterCircleHeadIconPath());
		m_state.SetToUIStateExtra("Hidden", p2: true);
	}

	public void SetMovement(bool p1, Vector2 p2)
	{
		IsMoving = p1;
		if (!p1 || p2.sqrMagnitude > 0.0001f)
		{
			MoveDirection = p2;
		}
	}

	public void SetModelVisible(bool p1)
	{
		m_hasModel = p1;
		ApplyDisplayState();
	}

	public void SetRepresentative(bool p1)
	{
		IsRepresentative = p1;
		ApplyDisplayState();
	}

	private void ApplyDisplayState()
	{
		CommonUIStateController state = m_state;
		string p;
		if (IsRepresentative)
		{
			p = (m_hasModel ? "Model" : m_portraitState);
		}
		else
		{
			p = "Hidden";
		}
		state.SetToUIStateExtra(p, p2: true, p3: false);
	}
}
