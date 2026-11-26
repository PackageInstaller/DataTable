using UnityEngine;

namespace Lens.Framework.UI;

public sealed class LGraphicMaterialFollowSetter : LGraphicMaterialSetterBase
{
	[SerializeField]
	protected LGraphicMaterialSetterBase m_FollowSetter;

	public LGraphicMaterialSetterBase FollowSetter
	{
		get
		{
			return m_FollowSetter;
		}
		set
		{
			if (!(m_FollowSetter != value))
			{
				return;
			}
			if (value == this)
			{
				Debug.LogError("Can't follow self");
				return;
			}
			if (m_FollowSetter != null)
			{
				m_FollowSetter.RemoveFollow(this);
			}
			m_FollowSetter = value;
			if (m_FollowSetter != null)
			{
				m_FollowSetter.AddFollow(this);
			}
			SetMaterialDirty();
		}
	}

	public override Material CreateModifiedMaterial(Material baseMaterial)
	{
		if (m_FollowSetter == null)
		{
			return baseMaterial;
		}
		return m_FollowSetter.CreateModifiedMaterial(baseMaterial);
	}

	public override void ReleaseModifiedMaterial(Material baseMaterial)
	{
		if (!(m_FollowSetter == null))
		{
			m_FollowSetter.ReleaseModifiedMaterial(baseMaterial);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (m_FollowSetter != null)
		{
			m_FollowSetter.AddFollow(this);
		}
	}
}
