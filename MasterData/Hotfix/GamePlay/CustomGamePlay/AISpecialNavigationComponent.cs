using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.AutoResetAfterSend)]
public class AISpecialNavigationComponent : BaseComponent
{
	[DontSerialize]
	private AISpecialNavigationComponent_SpecialPathType_OnRepNotify _OnRep_SpecialPathType;

	public float Duration;

	[ValueChangeNotify]
	public ENavigationSpecialPathType SpecialPathType;

	public ENavigationLinkTraverseType LinkTraverseType;

	public AISpecialNavigationComponent_SpecialPathType_OnRepNotify OnRep_SpecialPathType
	{
		get
		{
			if (_OnRep_SpecialPathType == null)
			{
				_OnRep_SpecialPathType = new AISpecialNavigationComponent_SpecialPathType_OnRepNotify();
			}
			return _OnRep_SpecialPathType;
		}
	}

	public bool Has_OnRep_SpecialPathType => _OnRep_SpecialPathType != null;

	public void SetAndSimulateOnRepSpecialPathType(World world, ENavigationSpecialPathType newValue)
	{
		OnRep_SpecialPathType.SaveOldValueParam(SpecialPathType);
		OnRep_SpecialPathType.SaveNewValueParam(newValue);
		SpecialPathType = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_SpecialPathType);
	}

	protected override void OnPartialReset()
	{
		_OnRep_SpecialPathType?.Reset();
	}

	public override void OnReset()
	{
		Duration = 0f;
		SpecialPathType = ENavigationSpecialPathType.None;
		LinkTraverseType = ENavigationLinkTraverseType.None;
	}

	public override bool AutoResetAfterSend()
	{
		OnReset();
		return base.AutoResetAfterSend();
	}
}
