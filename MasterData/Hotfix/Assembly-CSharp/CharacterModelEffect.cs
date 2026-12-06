using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class CharacterModelEffect : MonoBehaviour
{
	private CommonEffect _ce;

	private uint _remoteSerial;

	private bool _copyed;

	private Transform _transRoot;

	public void Init(uint in_remoteSerial)
	{
		_ce = GetComponent<CommonEffect>();
		_remoteSerial = in_remoteSerial;
		_copyed = false;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (!_copyed && _ce != null && _ce.effectAsset != null && (!_ce.useDelay || _ce.DelayTime <= 0f))
		{
			copyModelPose();
		}
		if (_transRoot != null && _transRoot.localPosition != Vector3.zero)
		{
			_transRoot.localPosition = Vector3.zero;
		}
	}

	private void copyModelPose()
	{
		if (_copyed)
		{
			return;
		}
		_copyed = true;
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(_remoteSerial);
		if (combater == null || combater.BindChar == null || combater.BindChar.ActiveModel == null || combater.BindChar.ActiveModel.rootBone == null)
		{
			return;
		}
		CommonModel activeModel = combater.BindChar.ActiveModel;
		base.transform.position = combater.BindChar.Position;
		Transform transform = base.transform.FindChildOfName("Appearance");
		if (transform == null)
		{
			return;
		}
		AnimationClip nowPlayingActionClip = activeModel.GetNowPlayingActionClip();
		if (!(nowPlayingActionClip == null))
		{
			float nowPlayingActionTime = activeModel.GetNowPlayingActionTime();
			Animator animator = transform.gameObject.SafeAddComponent<Animator>();
			animator.updateMode = AnimatorUpdateMode.AnimatePhysics;
			animator.avatar = null;
			AnimationComponent animationComponent = transform.gameObject.SafeAddComponent<AnimationComponent>();
			animationComponent.Layers.get_Item(0).Play(nowPlayingActionClip).Time = nowPlayingActionTime;
			animationComponent.Evaluate();
			_transRoot = transform.FindChildOfName("root");
			if (_transRoot != null)
			{
				_transRoot.transform.localPosition = Vector3.zero;
			}
		}
	}
}
