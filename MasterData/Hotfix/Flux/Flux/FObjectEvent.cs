using FluxEnum;
using UnityEngine;

namespace Flux;

[FEvent("GamoObject/FObjectEvent", typeof(FTrack))]
public class FObjectEvent : FContextEvent
{
	[SerializeField]
	private bool _active = true;

	private GameObject _ownerGO;

	[SerializeField]
	public ETransformType transformType;

	public string FirePointName = string.Empty;

	public int PointDistributionId;

	protected override void OnTrigger(float timeSinceTrigger)
	{
		if (_ownerGO == null)
		{
			_ownerGO = Owner.gameObject;
		}
	}

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		if (_ownerGO.activeSelf != _active)
		{
			_ownerGO.SetActive(_active);
		}
	}

	protected override void OnFinish()
	{
		_ownerGO.SetActive(!_active);
	}
}
