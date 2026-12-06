using System;
using System.Collections.Generic;
using System.Text;
using Cinemachine;
using UnityEngine;

namespace IWanna;

public class IWannaPlayerCameraBlackboard : IWannaBlackboardBase
{
	public CinemachineConfiner confiner;

	public CinemachineVirtualCamera virtualCamera;

	public float orthographicSize = 3f;

	[JDIMOFDFJIA]
	public Transform playerPosProxy;

	public float smoothTime = 0.08f;

	public float maxSpeed = 30f;

	public float deadZone = 0.0001f;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("orthographicSize", out value))
		{
			orthographicSize = Convert.ToSingle(value);
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"orthographicSize:{orthographicSize},");
	}
}
