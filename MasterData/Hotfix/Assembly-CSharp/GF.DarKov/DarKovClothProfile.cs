using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public sealed class DarKovClothProfile : ScriptableObject
{
	[Serializable]
	public sealed class GroupTemplate
	{
		public OHPOMAHOBMK group;

		[Range(0f, 1f)]
		public float damping = 0.9f;

		[Range(0f, 1f)]
		public float elasticity = 1f;

		[Range(0f, 1f)]
		public float stiffness = 1f;

		[Range(0f, 1f)]
		public float inert = 1f;

		public float particleRadius = 0.05f;

		public Vector3 gravity = Vector3.zero;

		public Vector3 force = Vector3.zero;

		public float endLength;

		public float updateRate = 60f;

		public DynamicBone.GDCAKPLHEPL freezeAxis;

		public AnimationCurve dampingDistrib = new AnimationCurve();

		public AnimationCurve elasticityDistrib = new AnimationCurve();

		public AnimationCurve stiffnessDistrib = new AnimationCurve();

		public AnimationCurve inertDistrib = new AnimationCurve();

		public AnimationCurve radiusDistrib = new AnimationCurve();
	}

	[Serializable]
	public sealed class ColliderSpec
	{
		public string bone;

		public string endBone;

		public float radius = 0.08f;
	}

	[SerializeField]
	private List<GroupTemplate> _groupTemplates = new List<GroupTemplate>
	{
		new GroupTemplate
		{
			group = OHPOMAHOBMK.Hem
		},
		new GroupTemplate
		{
			group = OHPOMAHOBMK.Ribbon
		},
		new GroupTemplate
		{
			group = OHPOMAHOBMK.Hair
		},
		new GroupTemplate
		{
			group = OHPOMAHOBMK.Other
		}
	};

	[SerializeField]
	private List<ColliderSpec> _colliderSpecs = new List<ColliderSpec>
	{
		new ColliderSpec
		{
			bone = "Hip_M",
			endBone = null,
			radius = 0.12f
		},
		new ColliderSpec
		{
			bone = "Hip_L",
			endBone = "Knee_L",
			radius = 0.1f
		},
		new ColliderSpec
		{
			bone = "Hip_R",
			endBone = "Knee_R",
			radius = 0.1f
		},
		new ColliderSpec
		{
			bone = "Knee_L",
			endBone = "Ankle_L",
			radius = 0.08f
		},
		new ColliderSpec
		{
			bone = "Knee_R",
			endBone = "Ankle_R",
			radius = 0.08f
		}
	};

	[SerializeField]
	private string _chainRootPattern = "^(Lf|Rt)_Cloth\\d+_001_jnt_skin$";

	[SerializeField]
	private List<string> _clothWordRoots = new List<string> { "cloth", "piaodai", "skirt", "dai", "hair" };

	public List<GroupTemplate> GroupTemplates => _groupTemplates;

	public List<ColliderSpec> ColliderSpecs => _colliderSpecs;

	public string ChainRootPattern => _chainRootPattern;

	public List<string> ClothWordRoots => _clothWordRoots;

	public static AnimationCurve DEDDFCBIHBJ(AnimationCurve IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return new AnimationCurve();
		}
		return new AnimationCurve(IMJEPJKHLDA.keys)
		{
			preWrapMode = IMJEPJKHLDA.preWrapMode,
			postWrapMode = IMJEPJKHLDA.postWrapMode
		};
	}

	public static GroupTemplate LLKKCLPKLNB(GroupTemplate IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		GroupTemplate groupTemplate = new GroupTemplate();
		IHHGEGPFKLI(IMJEPJKHLDA, groupTemplate);
		return groupTemplate;
	}

	public GroupTemplate AKDLNNMEGBO(OHPOMAHOBMK NLNIODAMACF)
	{
		for (int i = 0; i < _groupTemplates.Count; i++)
		{
			if (_groupTemplates.get_Item(i).group == NLNIODAMACF)
			{
				return _groupTemplates.get_Item(i);
			}
		}
		return null;
	}

	public static void ADELMNBLPMK(GroupTemplate CHBEHMCJIID, DynamicBone JDHGKBKLNCB)
	{
		if (CHBEHMCJIID != null && !(JDHGKBKLNCB == null))
		{
			JDHGKBKLNCB.m_Damping = CHBEHMCJIID.damping;
			JDHGKBKLNCB.m_Elasticity = CHBEHMCJIID.elasticity;
			JDHGKBKLNCB.m_Stiffness = CHBEHMCJIID.stiffness;
			JDHGKBKLNCB.m_Inert = CHBEHMCJIID.inert;
			JDHGKBKLNCB.m_Radius = CHBEHMCJIID.particleRadius;
			JDHGKBKLNCB.m_Gravity = CHBEHMCJIID.gravity;
			JDHGKBKLNCB.m_Force = CHBEHMCJIID.force;
			JDHGKBKLNCB.m_EndLength = CHBEHMCJIID.endLength;
			JDHGKBKLNCB.m_UpdateRate = CHBEHMCJIID.updateRate;
			JDHGKBKLNCB.m_FreezeAxis = CHBEHMCJIID.freezeAxis;
			JDHGKBKLNCB.m_DampingDistrib = CHBEHMCJIID.dampingDistrib;
			JDHGKBKLNCB.m_ElasticityDistrib = CHBEHMCJIID.elasticityDistrib;
			JDHGKBKLNCB.m_StiffnessDistrib = CHBEHMCJIID.stiffnessDistrib;
			JDHGKBKLNCB.m_InertDistrib = CHBEHMCJIID.inertDistrib;
			JDHGKBKLNCB.m_RadiusDistrib = CHBEHMCJIID.radiusDistrib;
		}
	}

	public static void IHHGEGPFKLI(GroupTemplate IMJEPJKHLDA, GroupTemplate DCPJCKFKKAP)
	{
		if (IMJEPJKHLDA != null && DCPJCKFKKAP != null)
		{
			DCPJCKFKKAP.group = IMJEPJKHLDA.group;
			DCPJCKFKKAP.damping = IMJEPJKHLDA.damping;
			DCPJCKFKKAP.elasticity = IMJEPJKHLDA.elasticity;
			DCPJCKFKKAP.stiffness = IMJEPJKHLDA.stiffness;
			DCPJCKFKKAP.inert = IMJEPJKHLDA.inert;
			DCPJCKFKKAP.particleRadius = IMJEPJKHLDA.particleRadius;
			DCPJCKFKKAP.gravity = IMJEPJKHLDA.gravity;
			DCPJCKFKKAP.force = IMJEPJKHLDA.force;
			DCPJCKFKKAP.endLength = IMJEPJKHLDA.endLength;
			DCPJCKFKKAP.updateRate = IMJEPJKHLDA.updateRate;
			DCPJCKFKKAP.freezeAxis = IMJEPJKHLDA.freezeAxis;
			DCPJCKFKKAP.dampingDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.dampingDistrib);
			DCPJCKFKKAP.elasticityDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.elasticityDistrib);
			DCPJCKFKKAP.stiffnessDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.stiffnessDistrib);
			DCPJCKFKKAP.inertDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.inertDistrib);
			DCPJCKFKKAP.radiusDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.radiusDistrib);
		}
	}

	public static void MBKCOCKPHHD(DynamicBone IMJEPJKHLDA, GroupTemplate DCPJCKFKKAP)
	{
		if (!(IMJEPJKHLDA == null) && DCPJCKFKKAP != null)
		{
			DCPJCKFKKAP.damping = IMJEPJKHLDA.m_Damping;
			DCPJCKFKKAP.elasticity = IMJEPJKHLDA.m_Elasticity;
			DCPJCKFKKAP.stiffness = IMJEPJKHLDA.m_Stiffness;
			DCPJCKFKKAP.inert = IMJEPJKHLDA.m_Inert;
			DCPJCKFKKAP.particleRadius = IMJEPJKHLDA.m_Radius;
			DCPJCKFKKAP.gravity = IMJEPJKHLDA.m_Gravity;
			DCPJCKFKKAP.force = IMJEPJKHLDA.m_Force;
			DCPJCKFKKAP.endLength = IMJEPJKHLDA.m_EndLength;
			DCPJCKFKKAP.updateRate = IMJEPJKHLDA.m_UpdateRate;
			DCPJCKFKKAP.freezeAxis = IMJEPJKHLDA.m_FreezeAxis;
			DCPJCKFKKAP.dampingDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.m_DampingDistrib);
			DCPJCKFKKAP.elasticityDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.m_ElasticityDistrib);
			DCPJCKFKKAP.stiffnessDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.m_StiffnessDistrib);
			DCPJCKFKKAP.inertDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.m_InertDistrib);
			DCPJCKFKKAP.radiusDistrib = DEDDFCBIHBJ(IMJEPJKHLDA.m_RadiusDistrib);
		}
	}

	public void ADELMNBLPMK(OHPOMAHOBMK NLNIODAMACF, DynamicBone JDHGKBKLNCB)
	{
		ADELMNBLPMK(AKDLNNMEGBO(NLNIODAMACF), JDHGKBKLNCB);
	}
}
