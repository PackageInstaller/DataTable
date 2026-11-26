using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Utility.LookAt;

public class SolverManager : MonoManualUpdate
{
	[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
	public bool fixTransforms;

	private Animator animator;

	private Animation legacy;

	private bool updateFrame;

	private bool componentInitiated;

	private string m_Name = string.Empty;

	private const string CompareStr = "107003";

	private bool _lastFixTransforms;

	private bool skipSolverUpdate;

	public override string ClassName => "SolverManager";

	public override bool ForceUpdateEveryFrame => false;

	public override int UpdateInterval { get; set; } = 1;

	private bool animatePhysics
	{
		get
		{
			if (animator != null)
			{
				return animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
			}
			if (legacy != null)
			{
				return legacy.animatePhysics;
			}
			return false;
		}
	}

	private bool isAnimated
	{
		get
		{
			if (!(animator != null))
			{
				return legacy != null;
			}
			return true;
		}
	}

	public bool forceUpdate { get; private set; }

	public void Disable()
	{
		Debug.Log("IK.Disable() is deprecated. Use enabled = false instead", transform);
		enabled = false;
	}

	protected virtual void InitiateSolver()
	{
	}

	protected virtual void UpdateSolver()
	{
	}

	protected virtual void FixTransforms()
	{
	}

	protected override bool CheckDirty()
	{
		if (!enabled || skipSolverUpdate || forceUpdate)
		{
			return false;
		}
		if (fixTransforms)
		{
			return true;
		}
		if (_lastFixTransforms != fixTransforms)
		{
			return true;
		}
		if (m_Name.Contains("107003"))
		{
			return true;
		}
		return false;
	}

	private void SyncDirtySnapshot()
	{
		_lastFixTransforms = fixTransforms;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (Application.isPlaying)
		{
			Initiate();
		}
	}

	private void Start()
	{
		Initiate();
		m_Name = gameObject.name;
	}

	private void Initiate()
	{
		if (!componentInitiated)
		{
			FindAnimatorRecursive(transform, findInChildren: true);
			InitiateSolver();
			componentInitiated = true;
		}
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE || forceUpdate)
		{
			InternalUpdate(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			_ = forceUpdate;
		}
	}

	public override void ManualUpdate()
	{
		InternalUpdate(Time.deltaTime);
		SyncDirtySnapshot();
	}

	private void InternalUpdate(float deltaTime)
	{
		if (!skipSolverUpdate && !animatePhysics)
		{
			if (fixTransforms)
			{
				FixTransforms();
			}
			if (m_Name.Contains("107003"))
			{
				fixTransforms = true;
			}
		}
	}

	private void FindAnimatorRecursive(Transform t, bool findInChildren)
	{
		if (isAnimated)
		{
			return;
		}
		animator = t.GetComponent<Animator>();
		legacy = t.GetComponent<Animation>();
		if (!isAnimated)
		{
			if ((animator == null) & findInChildren)
			{
				animator = t.GetComponentInChildren<Animator>();
			}
			if ((legacy == null) & findInChildren)
			{
				legacy = t.GetComponentInChildren<Animation>();
			}
			if (!isAnimated && t.parent != null)
			{
				FindAnimatorRecursive(t.parent, findInChildren: false);
			}
		}
	}

	private void FixedUpdate()
	{
		if (skipSolverUpdate)
		{
			skipSolverUpdate = false;
		}
		updateFrame = true;
		if (animatePhysics && fixTransforms)
		{
			FixTransforms();
		}
	}

	private void LateUpdate()
	{
		LateUpdateSolver();
	}

	private void LateUpdateSolver()
	{
		if (!skipSolverUpdate)
		{
			if (!animatePhysics)
			{
				updateFrame = true;
			}
			if (updateFrame)
			{
				updateFrame = false;
				UpdateSolver();
			}
		}
	}

	protected override void OnEnable()
	{
		m_Name = gameObject.name;
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<SolverManager, SolverManagerFallbackDriver>(this);
	}

	public void UpdateSolverExternal()
	{
		if (enabled)
		{
			skipSolverUpdate = true;
			UpdateSolver();
		}
	}

	public void SetForceUpdate(bool force)
	{
		forceUpdate = force;
		if (!force)
		{
			MarkDirty();
		}
	}
}
