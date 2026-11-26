using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellWumiOneTouchDrawBodyPart : UIModule
{
	public enum EBodyPartPort
	{
		Up,
		Right,
		Down,
		Left
	}

	public enum EBodyPartType
	{
		None,
		Body,
		Tail,
		Head
	}

	private const string ACTIVE_TURN = "active_turn";

	private const string ROATION_TURN = "roation_turn";

	private const string ACTIVE_STRAIGHT = "active_straight";

	private const string ROATION_STRAIGHT = "roation_straight";

	private const string ACTIVE_HEAD = "active_head";

	private const string ROATION_HEAD = "roation_head";

	private const string ACTIVE_TAIL = "active_tail";

	private const string ROATION_TAIL = "roation_tail";

	private const string RECT_POS = "rect_pos";

	private const string SCALE_TURN = "scale_turn";

	private GameObjectBinderWrapBool m_activeTurn;

	private RectTransformBinderWrapQuaternion m_roationTurn;

	private GameObjectBinderWrapBool m_activeStraight;

	private RectTransformBinderWrapQuaternion m_roationStraight;

	private GameObjectBinderWrapBool m_activeHead;

	private RectTransformBinderWrapQuaternion m_roationHead;

	private GameObjectBinderWrapBool m_activeTail;

	private RectTransformBinderWrapQuaternion m_roationTail;

	private RectTransformBinderWrapVector3 m_rectPos;

	private RectTransformBinderWrapVector3 m_scaleTurn;

	public EBodyPartType bodyPartType { get; private set; }

	public EBodyPartPort startPort { get; private set; }

	public EBodyPartPort endPort { get; private set; }

	private CellWumiOneTouchBodyPartOptions m_Options => options as CellWumiOneTouchBodyPartOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeTurn = new GameObjectBinderWrapBool("active_turn", bind);
		m_roationTurn = new RectTransformBinderWrapQuaternion("roation_turn", bind);
		m_activeStraight = new GameObjectBinderWrapBool("active_straight", bind);
		m_roationStraight = new RectTransformBinderWrapQuaternion("roation_straight", bind);
		m_activeHead = new GameObjectBinderWrapBool("active_head", bind);
		m_roationHead = new RectTransformBinderWrapQuaternion("roation_head", bind);
		m_activeTail = new GameObjectBinderWrapBool("active_tail", bind);
		m_roationTail = new RectTransformBinderWrapQuaternion("roation_tail", bind);
		m_rectPos = new RectTransformBinderWrapVector3("rect_pos", bind);
		m_scaleTurn = new RectTransformBinderWrapVector3("scale_turn", bind);
	}

	public override void Created()
	{
	}

	public bool TrySetBodyPart(EBodyPartType bodyPartType, EBodyPartPort startPort, EBodyPartPort endPort)
	{
		switch (bodyPartType)
		{
		case EBodyPartType.None:
			this.bodyPartType = bodyPartType;
			this.startPort = EBodyPartPort.Up;
			this.endPort = EBodyPartPort.Up;
			break;
		case EBodyPartType.Head:
			this.bodyPartType = bodyPartType;
			this.startPort = startPort;
			break;
		case EBodyPartType.Tail:
			this.bodyPartType = bodyPartType;
			this.endPort = endPort;
			break;
		case EBodyPartType.Body:
			if (!IsBodyPartValid(startPort, endPort))
			{
				return false;
			}
			this.bodyPartType = bodyPartType;
			this.startPort = startPort;
			this.endPort = endPort;
			break;
		default:
			return false;
		}
		RefreshBodyPartDisplay();
		return true;
	}

	public void RefreshBodyPartDisplay()
	{
		m_activeHead.Value = false;
		m_activeTail.Value = false;
		m_activeStraight.Value = false;
		m_activeTurn.Value = false;
		CellWumiOneTouchBodyPartOptions cellWumiOneTouchBodyPartOptions = m_Options;
		if (cellWumiOneTouchBodyPartOptions == null)
		{
			return;
		}
		switch (bodyPartType)
		{
		case EBodyPartType.Head:
			m_activeHead.Value = true;
			m_roationHead.Value = GetPortRotation(startPort, cellWumiOneTouchBodyPartOptions.headPort);
			break;
		case EBodyPartType.Tail:
			m_activeTail.Value = true;
			m_roationTail.Value = GetPortRotation(endPort, cellWumiOneTouchBodyPartOptions.tailPort);
			break;
		case EBodyPartType.Body:
		{
			if (!IsBodyPartValid(startPort, endPort))
			{
				break;
			}
			Quaternion rotation2;
			bool isMirror2;
			if (GetOppositePort(startPort) == endPort)
			{
				if (TryGetPairRotation(startPort, endPort, cellWumiOneTouchBodyPartOptions.straightStartPort, cellWumiOneTouchBodyPartOptions.straightEndPort, allowMirror: false, out var rotation, out var _))
				{
					m_activeStraight.Value = true;
					m_roationStraight.Value = rotation;
					m_scaleTurn.Value = Vector3.one;
				}
			}
			else if (TryGetPairRotation(startPort, endPort, cellWumiOneTouchBodyPartOptions.turnStartPort, cellWumiOneTouchBodyPartOptions.turnEndPort, allowMirror: true, out rotation2, out isMirror2))
			{
				m_activeTurn.Value = true;
				m_roationTurn.Value = rotation2;
				m_scaleTurn.Value = (isMirror2 ? new Vector3(-1f, 1f, 1f) : Vector3.one);
			}
			break;
		}
		case EBodyPartType.None:
			break;
		}
	}

	public void SetPosition(Vector2 position)
	{
		m_rectPos.Value = new Vector3(position.x, position.y, 0f);
	}

	private bool IsBodyPartValid(EBodyPartPort startPort, EBodyPartPort endPort)
	{
		return startPort != endPort;
	}

	private static EBodyPartPort GetOppositePort(EBodyPartPort port)
	{
		return (EBodyPartPort)((int)(port + 2) % 4);
	}

	private static Quaternion GetPortRotation(EBodyPartPort targetPort, EBodyPartPort referencePort)
	{
		return StepToRotation(GetRotateStep(referencePort, targetPort));
	}

	private static bool TryGetPairRotation(EBodyPartPort targetStart, EBodyPartPort targetEnd, EBodyPartPort referenceStart, EBodyPartPort referenceEnd, bool allowMirror, out Quaternion rotation, out bool isMirror)
	{
		rotation = Quaternion.identity;
		isMirror = false;
		for (int i = 0; i < 4; i++)
		{
			EBodyPartPort aStart = RotatePort(referenceStart, i);
			EBodyPartPort aEnd = RotatePort(referenceEnd, i);
			if (IsPairMatched(aStart, aEnd, targetStart, targetEnd))
			{
				rotation = StepToRotation(i);
				return true;
			}
		}
		if (!allowMirror || GetOppositePort(referenceStart) == referenceEnd)
		{
			return false;
		}
		if (referenceEnd == EBodyPartPort.Left || referenceEnd == EBodyPartPort.Right)
		{
			referenceEnd = GetOppositePort(referenceEnd);
		}
		if (referenceStart == EBodyPartPort.Left || referenceStart == EBodyPartPort.Right)
		{
			referenceStart = GetOppositePort(referenceStart);
		}
		for (int j = 0; j < 4; j++)
		{
			EBodyPartPort aStart2 = RotatePort(referenceStart, j);
			EBodyPartPort aEnd2 = RotatePort(referenceEnd, j);
			if (IsPairMatched(aStart2, aEnd2, targetStart, targetEnd))
			{
				isMirror = true;
				rotation = StepToRotation(j);
				return true;
			}
		}
		return false;
	}

	private static int GetRotateStep(EBodyPartPort from, EBodyPartPort to)
	{
		return (to - from + 4) % 4;
	}

	private static EBodyPartPort RotatePort(EBodyPartPort port, int step)
	{
		return (EBodyPartPort)((int)(port + step) % 4);
	}

	private static Quaternion StepToRotation(int step)
	{
		return Quaternion.Euler(0f, 0f, -90f * (float)step);
	}

	private static bool IsPairMatched(EBodyPartPort aStart, EBodyPartPort aEnd, EBodyPartPort bStart, EBodyPartPort bEnd)
	{
		if (aStart == bStart)
		{
			return aEnd == bEnd;
		}
		return false;
	}
}
