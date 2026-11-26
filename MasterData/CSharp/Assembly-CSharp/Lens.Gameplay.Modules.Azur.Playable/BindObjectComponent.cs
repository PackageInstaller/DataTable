using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class BindObjectComponent : BaseObjectComponent, IBindObjectHost
{
	private WorldItemBindPoint m_BindPoint;

	private int m_TargetPlayableObjectIndex = -1;

	private string m_TargetBindPointName;

	public void Attach(WorldItemBindPoint point)
	{
		if (!IsBinding())
		{
			m_BindPoint = point;
			TryAttachPoint();
		}
	}

	public void Detach()
	{
		if (IsBinding())
		{
			m_BindPoint = null;
			WorldEntity entity = BelongObject.entity;
			if (entity != null && entity.IsValid() && BelongObject != null && BelongObject.belongUnit != null && BelongObject.belongUnit.node != null)
			{
				entity.data.transform.SetParent(BelongObject.belongUnit.node.RootTrans);
			}
		}
	}

	public bool IsBinding()
	{
		return m_BindPoint;
	}

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		base.OnEntityCreated(playableObject);
		TryAttachPoint();
	}

	protected override void OnEntityDestroy(PlayableObject playableObject, int entityId)
	{
		base.OnEntityDestroy(playableObject, entityId);
		UnbindObject();
	}

	public void BindObject2Point(int targetIndex, string bindPointName)
	{
		UnbindObject();
		m_TargetPlayableObjectIndex = targetIndex;
		m_TargetBindPointName = bindPointName;
		PlayableObject playableObject = BelongObject.belongUnit.FindPlayableObject(m_TargetPlayableObjectIndex);
		if (playableObject != null)
		{
			playableObject.OnEntityCreated -= OnBindTargetEntityCreated;
			playableObject.OnEntityCreated += OnBindTargetEntityCreated;
		}
		TryBindObject();
	}

	public void UnbindObject()
	{
		PlayableObject playableObject = BelongObject.belongUnit?.FindPlayableObject(m_TargetPlayableObjectIndex);
		if (playableObject != null)
		{
			playableObject.OnEntityCreated -= OnBindTargetEntityCreated;
			m_TargetPlayableObjectIndex = -1;
			m_TargetBindPointName = null;
		}
		if ((bool)m_BindPoint)
		{
			m_BindPoint.Detach(this);
			m_BindPoint = null;
		}
	}

	private void TryBindObject()
	{
		PlayableObject playableObject = BelongObject.belongUnit.FindPlayableObject(m_TargetPlayableObjectIndex);
		if (playableObject == null || playableObject.entity == null || !playableObject.entity.IsValid())
		{
			return;
		}
		WorldItemController worldItemContrl = playableObject.entity.worldData.WorldItemContrl;
		if ((bool)worldItemContrl)
		{
			WorldItemBindPoint bindPoint = worldItemContrl.GetBindPoint(m_TargetBindPointName);
			if ((bool)bindPoint)
			{
				bindPoint.Attach(this);
			}
		}
	}

	private void TryAttachPoint()
	{
		if (IsBinding())
		{
			WorldEntity entity = BelongObject.entity;
			if (entity != null && entity.IsValid())
			{
				entity.data.transform.SetParent(m_BindPoint.transform);
			}
		}
	}

	private void OnBindTargetEntityCreated(PlayableObject playableObject)
	{
		TryBindObject();
	}
}
