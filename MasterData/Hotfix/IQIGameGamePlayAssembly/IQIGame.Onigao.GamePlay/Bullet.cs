using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class Bullet : IReusableClass
{
	public uint effect;

	public Vector3 startPos;

	public Vector3 curPos;

	public Vector3 targetPos;

	public float length;

	public Transform targetTrans;

	public BulletPath path;

	public float duration;

	public float curTime;

	public float startScale = 1f;

	public float endScale = 1f;

	public bool flyBack;

	public float hitDelay;

	public bool arrived;

	public Action onHit;

	public uint MaxStore => 3u;

	public void OnReset()
	{
		effect = 0u;
		startPos = default;
		curPos = default;
		targetPos = default;
		length = 0f;
		targetTrans = null;
		path = null;
		duration = 0f;
		curTime = 0f;
		onHit = null;
		startScale = 1f;
		endScale = 1f;
		flyBack = false;
		hitDelay = 0f;
		arrived = false;
	}
}
