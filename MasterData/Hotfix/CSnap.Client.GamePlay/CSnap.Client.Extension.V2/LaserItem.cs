using System;
using CustomGamePlay;
using CustomGamePlay.Math;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class LaserItem : LineExtensionItemBase
{
	public bool needParabolaCurve;

	[MinMaxSlider(3f, 30f)]
	public int samplePointNum = 10;

	[MinMaxSlider(0f, 1f)]
	public float k = 0.5f;

	private Transform _startTrans;

	private Transform _endTrans;

	private bool _needUpdate;

	private bool _validPointTrans;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		_needUpdate = false;
		_validPointTrans = false;
		if (spawnParam is VFXLaserEffectSpawnParam vFXLaserEffectSpawnParam)
		{
			renderer.SetPosition(0, vFXLaserEffectSpawnParam.startPosition.ToVector3());
			renderer.SetPosition(1, vFXLaserEffectSpawnParam.endPosition.ToVector3());
		}
		else if (spawnParam is VFXBindingChainEffectSpawnParam vFXBindingChainEffectSpawnParam)
		{
			_needUpdate = true;
			_startTrans = vFXBindingChainEffectSpawnParam.StartPointTrans;
			_endTrans = vFXBindingChainEffectSpawnParam.EndPointTrans;
			_validPointTrans = _startTrans != null && _endTrans != null;
		}
		if (needParabolaCurve)
		{
			_needUpdate = true;
		}
	}

	public override void OnDispose()
	{
		base.OnDispose();
		_needUpdate = false;
		_startTrans = null;
		_endTrans = null;
	}

	public override void OnUpdate(float delta)
	{
		if (!_initialized || !renderer.gameObject.activeInHierarchy || !_needUpdate)
		{
			return;
		}
		if (_validPointTrans)
		{
			renderer.SetPosition(0, _startTrans.position);
			int num = renderer.positionCount - 1;
			if (num < 1)
			{
				num = 1;
			}
			renderer.SetPosition(num, _endTrans.position);
		}
		if (needParabolaCurve)
		{
			UpdateParabolaCurve();
		}
	}

	public void UpdateParabolaCurve()
	{
		int positionCount = renderer.positionCount;
		Vector3 position = renderer.GetPosition(positionCount - 1);
		samplePointNum = Mathf.Clamp(samplePointNum, 3, 30);
		if (samplePointNum != positionCount)
		{
			renderer.positionCount = samplePointNum;
			renderer.SetPosition(positionCount - 1, position);
		}
		if (renderer.positionCount >= 2)
		{
			Vector3 position2 = renderer.GetPosition(0);
			for (int i = 0; i < samplePointNum; i++)
			{
				renderer.SetPosition(i, ParabolaCurve(position2, position, (float)i / (float)(samplePointNum - 1), k));
			}
		}
	}

	public static Vector3 ParabolaCurve(Vector3 A, Vector3 B, float t, float k)
	{
		float x = A.x + t * (B.x - A.x);
		float z = A.z + t * (B.z - A.z);
		float num = B.x - A.x;
		float num2 = B.z - A.z;
		float num3 = num * num + num2 * num2;
		float num4 = B.y - A.y;
		float y = A.y + num4 * t + k * num3 * t * (t - 1f);
		return new Vector3(x, y, z);
	}

	public void SetStartPointAndEndPoint(Vector3 start, Vector3 end)
	{
		int num = renderer.positionCount - 1;
		if (num < 1)
		{
			num = 1;
		}
		renderer.SetPosition(0, start);
		renderer.SetPosition(num, end);
		if (needParabolaCurve)
		{
			UpdateParabolaCurve();
		}
	}
}
