using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Gameplay;

public class DebugNetSystem : MonoUpdateSystemBase<Game>, IInitializeSystem, ISystem, ITearDownSystem
{
	public static bool OpenNetDebug;

	private float drawRetangleHeightRito = 0.2f;

	private float drawRetangleWidthRito = 0.05f;

	private int maxDebugFrameCount = 300;

	private List<int> allApplyFrameCountData = new List<int>();

	private List<int> allRecieveCountData = new List<int>();

	private List<int> frameRateCountData = new List<int>();

	private Material lineMaterial;

	private int _frame;

	private float m_deltaTime;

	public DebugNetSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetWorld() != null && OpenNetDebug)
		{
			_frame++;
			m_deltaTime += Time.deltaTime;
			if (m_deltaTime > 0.5f)
			{
				float f = (float)_frame / m_deltaTime;
				_frame = 0;
				frameRateCountData.Add(Mathf.RoundToInt(f));
				m_deltaTime = 0f;
			}
			else if (frameRateCountData.Count > 0)
			{
				frameRateCountData.Add(frameRateCountData.get_Item(frameRateCountData.Count - 1));
			}
			else
			{
				frameRateCountData.Add(0);
			}
			if (frameRateCountData.Count > maxDebugFrameCount)
			{
				frameRateCountData.RemoveAt(0);
			}
			allApplyFrameCountData.Add(GetWorld().DataStore.AttachedWorldStats.applySnapshotCount);
			if (allApplyFrameCountData.Count > maxDebugFrameCount)
			{
				allApplyFrameCountData.RemoveAt(0);
			}
			allRecieveCountData.Add(GetWorld().DataStore.AttachedWorldStats.recieveCount.get_Item(GetWorld().DataStore.AttachedWorldStats.recieveCount.Count - 1));
			if (allRecieveCountData.Count > maxDebugFrameCount)
			{
				allRecieveCountData.RemoveAt(0);
			}
		}
	}

	public void Initialize()
	{
		if (lineMaterial == null)
		{
			Shader shader = Shader.Find("UI/Default");
			if (shader != null)
			{
				lineMaterial = new Material(shader);
				lineMaterial.hideFlags = HideFlags.HideAndDontSave;
				drawRetangleWidthRito = 1f / (float)maxDebugFrameCount;
				drawRetangleHeightRito = 0.2f;
				RenderPipelineManager.endFrameRendering += endFrameRendering;
			}
			else
			{
				shader = Shader.Find("Universal Render Pipeline/LitStaticNew");
				lineMaterial = new Material(shader);
				lineMaterial.hideFlags = HideFlags.HideAndDontSave;
				drawRetangleWidthRito = 1f / (float)maxDebugFrameCount;
				drawRetangleHeightRito = 0.2f;
				RenderPipelineManager.endFrameRendering += endFrameRendering;
			}
		}
	}

	public void TearDown()
	{
		RenderPipelineManager.endFrameRendering -= endFrameRendering;
		if (lineMaterial != null)
		{
			Object.Destroy(lineMaterial);
		}
	}

	private void endFrameRendering(ScriptableRenderContext context, Camera[] cameras)
	{
		if (OpenNetDebug)
		{
			OnPostRender();
		}
	}

	private void OnPostRender()
	{
		if (allApplyFrameCountData.Count >= 2)
		{
			GL.PushMatrix();
			lineMaterial.SetColor("_Color", Color.yellow);
			lineMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(1);
			for (int i = 0; i < frameRateCountData.Count - 1; i++)
			{
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)i, (float)frameRateCountData.get_Item(i) * 0.01f));
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)(i + 1), (float)frameRateCountData.get_Item(i + 1) * 0.01f));
			}
			GL.End();
			GL.PopMatrix();
			GL.PushMatrix();
			lineMaterial.SetColor("_Color", Color.green);
			lineMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(1);
			for (int j = 0; j < allApplyFrameCountData.Count - 1; j++)
			{
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)j, (float)allApplyFrameCountData.get_Item(j) * drawRetangleHeightRito));
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)(j + 1), (float)allApplyFrameCountData.get_Item(j + 1) * drawRetangleHeightRito));
			}
			GL.End();
			GL.PopMatrix();
			GL.PushMatrix();
			lineMaterial.SetColor("_Color", Color.cyan);
			lineMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(1);
			for (int k = 0; k < allRecieveCountData.Count - 1; k++)
			{
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)k, 1f - (float)allRecieveCountData.get_Item(k) * drawRetangleHeightRito));
				GL.Vertex(new Vector3(drawRetangleWidthRito * (float)(k + 1), 1f - (float)allRecieveCountData.get_Item(k + 1) * drawRetangleHeightRito));
			}
			GL.End();
			GL.PopMatrix();
		}
	}
}
