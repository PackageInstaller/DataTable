using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class PlayerPCInput : IRecycle
{
	public KeyCode KeyCode;

	public float InitTime;

	public int InitFrameNum;

	public int LastUpdateDownFrame;

	public int LastUpdateUpFrame;

	public int MiddleUpFrameNum;

	public bool ExistKeyUpBeforeExecute()
	{
		if (MiddleUpFrameNum != 0)
		{
			return MiddleUpFrameNum < LastUpdateDownFrame;
		}
		return false;
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		KeyCode = KeyCode.None;
		InitTime = 0f;
		InitFrameNum = 0;
		LastUpdateDownFrame = 0;
		LastUpdateUpFrame = 0;
		MiddleUpFrameNum = 0;
	}

	public void OnDestroy()
	{
	}
}
