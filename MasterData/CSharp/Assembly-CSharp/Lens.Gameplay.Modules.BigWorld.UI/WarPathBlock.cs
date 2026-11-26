using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class WarPathBlock : MonoBehaviour, IBlock
{
	public GameObject phase1Node;

	public GameObject phase2Node;

	public GameObject phase3Node;

	public LImage phase1;

	public LImage phase2;

	public LImage phase3;

	public LImage bgLight;

	public LText text;

	public LImage textFrame;

	public LImage textLight;

	public Transform node;

	private MyFloat m_lastWarPath = -1;

	private MyFloat target = 0;

	private MyFloat current = 0;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		target = 0;
		current = -1;
		m_lastWarPath = -1;
		Refresh();
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
		if (WorldProxy.IsInitDone())
		{
			Refresh();
		}
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}

	public void Refresh()
	{
	}

	private void ChangeAlpha(float alp)
	{
		Color color = text.color;
		color.a = alp;
		text.color = color;
		color = textFrame.color;
		color.a = alp;
		textFrame.color = color;
	}
}
