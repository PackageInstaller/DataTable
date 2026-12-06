using GameLogic.Helper;
using UnityEngine;

public class Button_GotoSystem : MonoBehaviour
{
	public GotoPage page;

	public string param;

	private void Awake()
	{
		GLMisc.AddButtonListener(transform, OnClick_GotoSystem);
	}

	public void OnClick_GotoSystem()
	{
		HelperGotoUI.Go($"{(int)page};{param}");
	}
}
