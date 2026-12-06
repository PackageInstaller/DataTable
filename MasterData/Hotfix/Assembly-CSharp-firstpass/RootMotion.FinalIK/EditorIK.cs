using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

[ExecuteInEditMode]
public class EditorIK : MonoBehaviour
{
	[Tooltip("If slot assigned, will update Animator before IK.")]
	public Animator animator;

	[Tooltip("Create/Final IK/Editor IK Pose")]
	public EditorIKPose defaultPose;

	[HideInInspector]
	public Transform[] bones = new Transform[0];

	[CompilerGenerated]
	private IK IMPPOKCMMND__BackingField;

	public IK PLCPKFDFEGJ
	{
		[CompilerGenerated]
		get
		{
			return IMPPOKCMMND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMPPOKCMMND__BackingField = value;
		}
	}

	public void Update()
	{
		if (Application.isPlaying || PLCPKFDFEGJ == null || !PLCPKFDFEGJ.enabled || !PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor)
		{
			return;
		}
		if (bones.Length == 0)
		{
			bones = PLCPKFDFEGJ.transform.GetComponentsInChildren<Transform>();
		}
		if (bones.Length == 0 || !defaultPose.KCCFLHAEGFG(bones))
		{
			return;
		}
		PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = false;
		if (!PLCPKFDFEGJ.DHGJKKAFHDN().initiated)
		{
			PLCPKFDFEGJ.DHGJKKAFHDN().DIJEBFFMCGA(PLCPKFDFEGJ.transform);
		}
		if (PLCPKFDFEGJ.DHGJKKAFHDN().initiated)
		{
			PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = true;
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				animator.Update(Time.deltaTime);
			}
			PLCPKFDFEGJ.DHGJKKAFHDN().Update();
		}
	}

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			if (PLCPKFDFEGJ == null)
			{
				PLCPKFDFEGJ = GetComponent<IK>();
			}
			if (PLCPKFDFEGJ == null)
			{
				Debug.LogError("EditorIK needs to have an IK component on the same GameObject.", transform);
			}
			else if (bones.Length == 0)
			{
				bones = PLCPKFDFEGJ.transform.GetComponentsInChildren<Transform>();
			}
		}
	}

	private void OnDisable()
	{
		if (!Application.isPlaying)
		{
			if (defaultPose != null && defaultPose.poseStored)
			{
				defaultPose.KCCFLHAEGFG(bones);
			}
			if (PLCPKFDFEGJ != null)
			{
				PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = false;
			}
		}
	}

	public void CEIFKAIBNMG()
	{
		bones = PLCPKFDFEGJ.transform.GetComponentsInChildren<Transform>();
		defaultPose.AOMCNIGLHCH(bones);
	}

	public bool DIJEBFFMCGA()
	{
		if (defaultPose == null)
		{
			return false;
		}
		if (!defaultPose.poseStored)
		{
			return false;
		}
		if (bones.Length == 0)
		{
			return false;
		}
		if (PLCPKFDFEGJ == null)
		{
			PLCPKFDFEGJ = GetComponent<IK>();
		}
		if (PLCPKFDFEGJ == null)
		{
			Debug.LogError("EditorIK can not find an IK component.", transform);
			return false;
		}
		defaultPose.KCCFLHAEGFG(bones);
		PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = false;
		PLCPKFDFEGJ.DHGJKKAFHDN().DIJEBFFMCGA(PLCPKFDFEGJ.transform);
		PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = true;
		return true;
	}

	private void OnDestroy()
	{
		if (!Application.isPlaying && !(PLCPKFDFEGJ == null))
		{
			if (bones.Length == 0)
			{
				bones = PLCPKFDFEGJ.transform.GetComponentsInChildren<Transform>();
			}
			if (defaultPose != null && defaultPose.poseStored && bones.Length != 0)
			{
				defaultPose.KCCFLHAEGFG(bones);
			}
			PLCPKFDFEGJ.DHGJKKAFHDN().executedInEditor = false;
		}
	}
}
