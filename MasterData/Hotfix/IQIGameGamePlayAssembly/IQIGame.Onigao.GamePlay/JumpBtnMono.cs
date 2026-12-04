using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExButton))]
public class JumpBtnMono : MonoBehaviour
{
	[Header("跳转ID")]
	[SerializeField]
	private int JumpId;

	private void Awake()
	{
		GetComponent<ExButton>().onClick.AddListener(ClickJumpBtn);
	}

	private void ClickJumpBtn()
	{
		if (JumpId > 0)
		{
			Singleton<JumpModule>.Instance.JumpTo(JumpId).Forget();
		}
	}
}
