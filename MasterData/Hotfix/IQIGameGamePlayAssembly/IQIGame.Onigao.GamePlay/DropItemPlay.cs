using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class DropItemPlay : IReusableClass
{
	private AutoResetUniTaskCompletionSource _throwAnimTask;

	private AutoResetUniTaskCompletionSource _followAnimTask;

	[ClassPoolCheckIgnore]
	private int _playVersion;

	protected Vector3 _startPosition;

	protected Vector3? _landingPosition;

	protected readonly float _gravity = 9.8f;

	protected Entity _dropEntity;

	protected float _throwFlightTime;

	protected Vector3 _throwVelocity;

	protected float _throwTimeElapsed;

	protected Transform _followingTrans;

	protected Vector3 _flyingStartPos;

	protected float _followTimeElapsed;

	protected uint _delayTimer;

	public bool isExpired { get; private set; }

	public abstract Transform dropHolder { get; }

	public abstract TViewEntity playerAvatarEntity { get; }

	public virtual uint MaxStore => 10u;

	public abstract Entity CreateDrop(int itemCid, bool isLightBeam);

	public abstract UniTask<EntityLoadState> LoadDrop(Entity entity, Vector3 position);

	public abstract void HideDrop(Entity entity);

	public virtual async UniTask Show(int itemCid, int itemNum, Vector3 startPosition, Vector3 landingPosition)
	{
		int version = ++_playVersion;
		try
		{
			_startPosition = startPosition;
			_dropEntity = CreateDrop(itemCid, isLightBeam: false);
			EntityLoadState entityLoadState = await LoadDrop(_dropEntity, landingPosition);
			if (version != _playVersion || entityLoadState == EntityLoadState.Error)
			{
				return;
			}
			await ThrowDropTo(landingPosition);
			if (version != _playVersion)
			{
				return;
			}
			Entity beamEntity = CreateDrop(itemCid, isLightBeam: true);
			entityLoadState = await LoadDrop(beamEntity, landingPosition);
			if (version != _playVersion || entityLoadState == EntityLoadState.Error)
			{
				return;
			}
			_delayTimer = ManagerCenter.Timer.StartOneTimer(1f);
			await _delayTimer.AwaitTimer();
			if (version == _playVersion)
			{
				_delayTimer = 0u;
				HideDrop(beamEntity);
				await FollowPlayer();
				if (version == _playVersion)
				{
					HideDrop(_dropEntity);
					CfgItem cfgItem = TableCenter.item.Get(itemCid);
					ManagerCenter.Audio.PlayAudioById(APICommonScenePlay.GetDropItemArriveSound(cfgItem.Quality));
					NoticeModule.ShowGetItemOnSecondarySystemNoticePanel(itemCid, itemNum);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (version == _playVersion)
			{
				_delayTimer = 0u;
				isExpired = true;
			}
		}
	}

	private UniTask ThrowDropTo(Vector3 landingPosition)
	{
		_landingPosition = landingPosition;
		float num = Vector3.Distance(new Vector3(_startPosition.x, 0f, _startPosition.z), new Vector3(landingPosition.x, 0f, landingPosition.z));
		_throwFlightTime = num / 0.8f;
		Vector3 normalized = (landingPosition - _startPosition).normalized;
		_throwVelocity = normalized * 0.8f;
		_throwVelocity.y = (landingPosition.y - _startPosition.y + 0.5f * _gravity * _throwFlightTime * _throwFlightTime) / _throwFlightTime;
		_throwAnimTask = AutoResetUniTaskCompletionSource.Create();
		return _throwAnimTask.Task;
	}

	private UniTask FollowPlayer()
	{
		EntityBindPointComponent component = playerAvatarEntity.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		if (component == null)
		{
			_followingTrans = playerAvatarEntity.transform;
		}
		else
		{
			_followingTrans = component.GetBindPoint(EntityBindPointCommonType.Middle);
		}
		_flyingStartPos = _dropEntity.transform.position;
		_followAnimTask = AutoResetUniTaskCompletionSource.Create();
		return _followAnimTask.Task;
	}

	public void Update(float deltaTime)
	{
		if (_landingPosition.HasValue)
		{
			_throwTimeElapsed += deltaTime;
			if (_throwTimeElapsed <= _throwFlightTime)
			{
				Vector3 position = _startPosition + _throwVelocity * _throwTimeElapsed;
				position.y = _startPosition.y + _throwVelocity.y * _throwTimeElapsed - 0.5f * _gravity * _throwTimeElapsed * _throwTimeElapsed;
				_dropEntity.transform.position = position;
			}
			else
			{
				_landingPosition = null;
				if (_throwAnimTask != null)
				{
					AutoResetUniTaskCompletionSource throwAnimTask = _throwAnimTask;
					_throwAnimTask = null;
					throwAnimTask.TrySetResult();
				}
			}
		}
		if (!(_followingTrans != null))
		{
			return;
		}
		_followTimeElapsed += deltaTime;
		float t = _followTimeElapsed / 0.5f;
		Transform transform = _dropEntity.transform;
		transform.position = Vector3.Lerp(_flyingStartPos, _followingTrans.position, t);
		if ((transform.position - _followingTrans.position).sqrMagnitude < 0.01f)
		{
			transform.position = _followingTrans.position;
			_followingTrans = null;
			if (_followAnimTask != null)
			{
				AutoResetUniTaskCompletionSource followAnimTask = _followAnimTask;
				_followAnimTask = null;
				followAnimTask.TrySetResult();
			}
		}
	}

	private void ClearDelayTimer()
	{
		if (_delayTimer != 0)
		{
			uint delayTimer = _delayTimer;
			_delayTimer = 0u;
			delayTimer.StopTimer();
		}
	}

	public void OnReset()
	{
		_playVersion++;
		ClearDelayTimer();
		if (_throwAnimTask != null)
		{
			AutoResetUniTaskCompletionSource throwAnimTask = _throwAnimTask;
			_throwAnimTask = null;
			throwAnimTask.TrySetCanceled();
		}
		if (_followAnimTask != null)
		{
			AutoResetUniTaskCompletionSource followAnimTask = _followAnimTask;
			_followAnimTask = null;
			followAnimTask.TrySetCanceled();
		}
		_startPosition = default;
		_landingPosition = null;
		_dropEntity = null;
		_throwFlightTime = 0f;
		_throwVelocity = default;
		_throwTimeElapsed = 0f;
		isExpired = false;
		_followingTrans = null;
		_flyingStartPos = default;
		_followTimeElapsed = 0f;
	}

	public virtual void Release()
	{
		ClassPool.PutAutoType(this);
	}
}
