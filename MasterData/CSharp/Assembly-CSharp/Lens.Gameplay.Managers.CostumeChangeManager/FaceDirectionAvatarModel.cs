using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class FaceDirectionAvatarModel : AvatarModelBase
{
	private bool m_directionDirty;

	private bool m_eyebrowScaleDirty;

	private Vector3 m_forwardWS;

	private Vector3 m_leftWS;

	private float m_eyebrowScale = 1f;

	public override string modelName => "FaceDirectionAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public override void OnInitialize()
	{
		registry.OnLateUpdate += OnLateUpdate;
	}

	public override void OnDestroy()
	{
		registry.OnLateUpdate -= OnLateUpdate;
	}

	public void OnLateUpdate()
	{
		if (HasDirectionChanged())
		{
			m_directionDirty = true;
		}
		if (HasEyebrowScaleChanged())
		{
			m_eyebrowScaleDirty = true;
		}
		if (m_directionDirty)
		{
			UpdateFaceDirection();
		}
		if (m_eyebrowScaleDirty)
		{
			UpdateFaceEyebrowScale();
		}
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.PartUpdated:
			OnPartUpdated();
			break;
		case EAvatarEvent.MaterialMapUpdated:
			UpdateFaceDirection();
			HasEyebrowScaleChanged();
			UpdateFaceEyebrowScale();
			break;
		}
	}

	private void OnPartUpdated()
	{
		m_directionDirty = true;
		m_eyebrowScaleDirty = true;
	}

	private bool HasDirectionChanged()
	{
		Transform headRoot = avatar.headRoot;
		if (!headRoot)
		{
			return false;
		}
		Vector3 up = headRoot.up;
		Vector3 forward = headRoot.forward;
		int num;
		if (!(Vector3.Distance(up, m_forwardWS) > 0f))
		{
			num = ((Vector3.Distance(forward, m_leftWS) > 0f) ? 1 : 0);
			if (num == 0)
			{
				goto IL_005e;
			}
		}
		else
		{
			num = 1;
		}
		m_forwardWS = up;
		m_leftWS = forward;
		goto IL_005e;
		IL_005e:
		return (byte)num != 0;
	}

	private bool HasEyebrowScaleChanged()
	{
		float num = Mathf.Abs(avatar.transform.lossyScale.x);
		if (num < 0.0001f)
		{
			num = 1f;
		}
		if (Mathf.Approximately(num, m_eyebrowScale))
		{
			return false;
		}
		m_eyebrowScale = num;
		return true;
	}

	public void UpdateFaceDirection()
	{
		m_directionDirty = false;
		foreach (AvatarPart value in sData.part.avatarPartMap.Values)
		{
			if (IsFacePart(value.partType))
			{
				value.SetDirection(m_forwardWS, m_leftWS);
			}
		}
	}

	public void UpdateFaceEyebrowScale()
	{
		m_eyebrowScaleDirty = false;
		foreach (AvatarPart value in sData.part.avatarPartMap.Values)
		{
			if (IsFacePart(value.partType))
			{
				value.SetEyebrowScale(m_eyebrowScale);
			}
		}
	}

	private bool IsFacePart(PartAsset.PartType partType)
	{
		if (partType != PartAsset.PartType.none)
		{
			return (partType & PartAsset.PartType.biologyFace) == partType;
		}
		return false;
	}
}
