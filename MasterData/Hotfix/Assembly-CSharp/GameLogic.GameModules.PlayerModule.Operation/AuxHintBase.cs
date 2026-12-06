using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule.Operation;

public abstract class AuxHintBase : MonoBehaviour
{
	private int _index = -1;

	protected AuxOperationManager _mgr;

	private OpHintGroup _group;

	protected float _vel;

	protected float _angle;

	protected bool _inited;

	protected float _sensitivity;

	public OpHintGroup Group => _group;

	protected abstract void Draw(OpHintData data);

	protected abstract void Move();

	private void Awake()
	{
		Init();
	}

	private void LateUpdate()
	{
		if (_inited)
		{
			Move();
			float y = Mathf.SmoothDamp(0f, _angle, ref _vel, _sensitivity);
			transform.localEulerAngles += new Vector3(0f, y, 0f);
		}
	}

	private void OnDestroy()
	{
		Dispose();
	}

	protected virtual void Init()
	{
		_mgr = Singleton<AuxOperationManager>.Get();
	}

	protected virtual void Dispose()
	{
		_group.Dispose();
		_index = -1;
	}

	public virtual void InitData(DCombater owner, OpHintGroup group)
	{
		_group = group;
	}

	public void DrawHint(int index)
	{
		if (_group != null && index >= 0 && _index != index)
		{
			_index = index;
			OpHintData data = _group.GetData(index);
			if (!string.IsNullOrEmpty(data.show))
			{
				Draw(data);
			}
		}
	}
}
