using Framework.Helper;
using GameLogic.GameModules.StoryModule;
using UnityEngine;

namespace GameLogic.UI;

public class BubbleJump : MonoBehaviour
{
	public Transform uiTrans_rotate;

	public float ui_TransSpeed = 3f;

	public float ui_AlphaSpeed = 2f;

	public float addJumpValue = 0.1f;

	public SpriteRenderer[] uiArrJumpSprites;

	public bool isPingPong;

	private int _startIndex;

	private Vector3[] uiArrTranPos;

	private float addtime;

	private float reducetime;

	private Transform[] uiArrJumptrans;

	private float pingpong = 1f;

	private void Start()
	{
		int num = uiArrJumpSprites.Length;
		uiArrTranPos = new Vector3[num];
		uiArrJumptrans = new Transform[num];
		for (int i = 0; i < num; i++)
		{
			uiArrJumptrans[i] = uiArrJumpSprites[i].transform;
			uiArrTranPos[i] = uiArrJumptrans[i].localPosition;
		}
	}

	private void Update()
	{
		if (isPingPong)
		{
			JumpPingPong();
		}
		else
		{
			Jump();
		}
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera != null)
		{
			transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
		}
		bool flag = DramaAgent.HideBubbleCount == 0;
		if (uiTrans_rotate.gameObject.activeSelf != flag)
		{
			uiTrans_rotate.gameObject.SetActive(flag);
		}
	}

	private void Jump()
	{
		if (_startIndex < uiArrJumpSprites.Length)
		{
			addtime += Time.deltaTime * ui_TransSpeed;
			uiArrJumptrans[_startIndex].localPosition = new Vector3(uiArrTranPos[_startIndex].x, Mathf.Lerp(uiArrTranPos[_startIndex].y, uiArrTranPos[_startIndex].y + addJumpValue, addtime), 0f);
		}
		else
		{
			reducetime += Time.deltaTime * ui_AlphaSpeed;
			for (int i = 0; i < uiArrJumpSprites.Length; i++)
			{
				Color color = uiArrJumpSprites[i].color;
				color.a = Mathf.Lerp(1f, 0f, reducetime);
				uiArrJumpSprites[i].color = color;
			}
		}
		if (reducetime >= 1f)
		{
			for (int j = 0; j < uiArrJumpSprites.Length; j++)
			{
				Color color2 = uiArrJumpSprites[j].color;
				color2.a = 1f;
				uiArrJumpSprites[j].color = color2;
				uiArrJumpSprites[j].transform.localPosition = uiArrTranPos[j];
			}
			addtime = 0f;
			reducetime = 0f;
			_startIndex = 0;
		}
		if (addtime >= 1f)
		{
			addtime = 0f;
			_startIndex++;
		}
	}

	private void JumpPingPong()
	{
		if (_startIndex < uiArrJumpSprites.Length && _startIndex >= 0)
		{
			addtime += Time.deltaTime * ui_TransSpeed * pingpong;
			uiArrJumptrans[_startIndex].localPosition = new Vector3(uiArrTranPos[_startIndex].x, Mathf.Lerp(uiArrTranPos[_startIndex].y, uiArrTranPos[_startIndex].y + addJumpValue, addtime), 0f);
			if (pingpong < 0f)
			{
				if (addtime < 0f)
				{
					addtime = 1f;
					_startIndex--;
				}
			}
			else if (addtime >= 1f)
			{
				addtime = 0f;
				_startIndex++;
			}
		}
		else if (_startIndex >= uiArrJumpSprites.Length)
		{
			pingpong = -1f;
			addtime = 1f;
			_startIndex = uiArrJumpSprites.Length - 1;
		}
		else
		{
			pingpong = 1f;
			addtime = 0f;
			_startIndex = 0;
		}
	}
}
