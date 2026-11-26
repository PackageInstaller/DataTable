using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Range;
using Lens.Gameplay.Modules.Azur;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPBehavior : MonoBehaviour, ICacheAble, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	[SerializeField]
	private int m_EEPConfigID;

	[SerializeField]
	private int m_EEPTemplateID;

	[SerializeField]
	private uint m_DynamicID;

	private bool m_Registered;

	public bool cacheFlag { get; set; }

	public ECollisionMask kMask => (ECollisionMask)12;

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public bool FieldEnabled { get; private set; }

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	public event Action EventOnTrigger;

	public void Reset2Cache()
	{
		m_EEPConfigID = 0;
		m_EEPTemplateID = 0;
		m_DynamicID = 0u;
		UnRegisterSafely();
		EventOnTrigger = null;
	}

	public void Init(EEPCreateData createData, uint dynamicID)
	{
		m_EEPConfigID = createData.eepID;
		m_EEPTemplateID = createData.templateID;
		m_DynamicID = dynamicID;
		transform.position = createData.position;
		transform.rotation = createData.rotation;
		this.Register();
		m_Registered = true;
		BaseRangeCreateData triggerCreateData = createData.triggerCreateData;
		if (triggerCreateData != null)
		{
			if (!(triggerCreateData is BoxRangeCreateData boxRangeCreateData))
			{
				if (!(triggerCreateData is SphereRangeCreateData sphereRangeCreateData))
				{
					if (triggerCreateData is CapsuleRangeCreateData { axisDirection: var axisDirection } capsuleRangeCreateData)
					{
						Vector3 vector = axisDirection switch
						{
							EAxisDirection.XAxis => Vector3.right, 
							EAxisDirection.ZAxis => Vector3.forward, 
							_ => Vector3.up, 
						};
						Vector3 vector2 = capsuleRangeCreateData.rotation * vector;
						float height = Mathf.Max(0f, capsuleRangeCreateData.height - capsuleRangeCreateData.radius * 2f);
						this.UpdateField(new GCapsule(capsuleRangeCreateData.position, capsuleRangeCreateData.radius, vector2, height));
					}
				}
				else
				{
					GSphere sdfWS = new GSphere(sphereRangeCreateData.position, sphereRangeCreateData.radius);
					this.UpdateField(sdfWS);
				}
			}
			else
			{
				GBox sdfWS2 = new GBox(boxRangeCreateData.position, boxRangeCreateData.boxSize);
				this.UpdateField(sdfWS2);
			}
		}
		else
		{
			GSphere sdfWS3 = new GSphere(createData.position, 0.4f);
			this.UpdateField(sdfWS3);
		}
		if (m_DynamicID == 0)
		{
			name = $"EEP-{m_EEPConfigID}-{m_EEPTemplateID}";
		}
		else
		{
			name = $"DynamicEEP-{m_EEPTemplateID}-{m_DynamicID}";
		}
	}

	private void OnEnable()
	{
		FieldEnabled = true;
	}

	private void OnDisable()
	{
		FieldEnabled = false;
	}

	private void OnDestroy()
	{
		UnRegisterSafely();
	}

	private void UnRegisterSafely()
	{
		if (m_Registered)
		{
			m_Registered = false;
			this.UnRegister();
		}
	}

	public void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		EventOnTrigger?.Invoke();
	}

	public void ResetEEP()
	{
		int eEPConfigID = m_EEPConfigID;
		int eEPTemplateID = m_EEPTemplateID;
		uint dynamicID = m_DynamicID;
		if (dynamicID == 0)
		{
			AzurWorld.EEPMgr.RemoveEEP(eEPConfigID);
			AzurWorld.EEPMgr.CreateEEP(eEPConfigID, eEPTemplateID);
			return;
		}
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		AzurWorld.EEPMgr.RemoveDynamicEEP(dynamicID);
		AzurWorld.EEPMgr.CreateDynamicEEP(eEPTemplateID, position, rotation);
	}
}
