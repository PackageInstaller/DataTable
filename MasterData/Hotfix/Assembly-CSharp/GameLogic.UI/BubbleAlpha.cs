using Framework.Helper;
using GameLogic.GameModules.StoryModule;
using UnityEngine;

namespace GameLogic.UI;

public class BubbleAlpha : MonoBehaviour
{
	public Transform uiTrans_rotate;

	public float ui_AlphaSpeed = 0.5f;

	public SpriteRenderer[] uiArrJumpSprites;

	private int _startIndex;

	private int _lenght;

	private float reducetime;

	private void Start()
	{
		_lenght = uiArrJumpSprites.Length;
		Init();
	}

	private void Update()
	{
		Alpha();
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

	private void Alpha()
	{
		if (_startIndex < _lenght)
		{
			reducetime += Time.deltaTime * ui_AlphaSpeed;
			Color color = uiArrJumpSprites[_startIndex].color;
			color.a = Mathf.Lerp(0f, 1f, reducetime);
			uiArrJumpSprites[_startIndex].color = color;
		}
		else
		{
			Init();
		}
		if (reducetime >= 1f)
		{
			reducetime = 0f;
			_startIndex++;
		}
	}

	private void Init()
	{
		for (int i = 0; i < _lenght; i++)
		{
			Color color = uiArrJumpSprites[i].color;
			color.a = 0f;
			uiArrJumpSprites[i].color = color;
		}
		reducetime = 0f;
		_startIndex = 0;
	}
}
