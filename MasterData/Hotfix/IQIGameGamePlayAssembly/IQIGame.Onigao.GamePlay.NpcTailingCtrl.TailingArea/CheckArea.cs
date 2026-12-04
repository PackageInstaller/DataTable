using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public class CheckArea : BaseTailingArea
{
	private float CHECK_TIME;

	private float _checkTime;

	private bool _isChecking;

	private TailingNpcEntity _npc;

	private List<int> _bubbleIds;

	public override void Init(TailingAreaMono tailingAreaMono)
	{
		base.Init(tailingAreaMono);
		if (tailingAreaMono is TailingCheckAreaMono tailingCheckAreaMono)
		{
			CHECK_TIME = tailingCheckAreaMono.checkTime;
			_bubbleIds = new List<int>();
			_bubbleIds.AddRange(tailingCheckAreaMono.bubbleIds);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_isChecking)
		{
			_checkTime += deltaTime;
			if (_checkTime >= CHECK_TIME)
			{
				_npc?.SetCheckState(isCheck: false);
				_npc = null;
				_checkTime = 0f;
				_isChecking = false;
			}
		}
	}

	protected override void OnEnterArea(TEntity entity)
	{
		if (entity is TailingNpcEntity { isTrackingTarget: not false } tailingNpcEntity)
		{
			if (_bubbleIds.Count > 0)
			{
				tailingNpcEntity.ShowBubble(_bubbleIds.get_Item(Random.Range(0, _bubbleIds.Count)));
			}
			tailingNpcEntity.SetCheckState(isCheck: true);
			_npc = tailingNpcEntity;
			_isChecking = true;
			tailingNpcEntity.animatorAgent.CrossFade(AnimationConst.Name_Survey, 0f);
		}
	}

	protected override void OnExitArea(TEntity entity)
	{
	}

	protected override void OnDispose()
	{
		if (_npc != null)
		{
			_npc = null;
		}
		_bubbleIds.Clear();
		_bubbleIds = null;
		_isChecking = false;
		_checkTime = 0f;
		CHECK_TIME = 0f;
	}
}
