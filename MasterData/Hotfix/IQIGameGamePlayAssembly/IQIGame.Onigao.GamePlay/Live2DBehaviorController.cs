using System;
using System.Collections.Generic;
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class Live2DBehaviorController : UniAnimBehaviorController
{
	[Serializable]
	public class ModelPart
	{
		public GameObject gameObject;

		public GameObject dummyGameObject;

		public ELive2DModelPart partType;
	}

	public Animator animator;

	public PlayableDirector timelineDirector;

	public CubismRenderController render;

	public CubismExpressionController expression;

	public List<ModelPart> modelParts = new List<ModelPart>();

	public Live2DBehaviorController bgController;

	public string resourceName;

	public void SetSortingOrder(string layerName, int orderLayer)
	{
		render.SortingMode = CubismSortingMode.BackToFrontZ;
		render.SortingLayer = layerName;
		render.SortingOrder = orderLayer;
		render.DepthOffset = 0.001f;
		ParticleSystemRenderer[] array = effectRenderers;
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].sortingLayerName = layerName;
				array[i].sortingOrder = orderLayer;
			}
		}
	}

	public void ResetState(string resourceName = "")
	{
		render.Opacity = 0f;
		render.OnLateUpdate();
		render.OnLateUpdate();
		render.Opacity = 1f;
		render.ModelMultiplyColor = Color.white;
		PlayExpression(string.Empty, resourceName);
	}

	public void PlayExpression(string expression, string resourceName = "")
	{
		if (this.expression == null || this.expression.ExpressionsList == null)
		{
			return;
		}
		CubismExpressionData[] cubismExpressionObjects = this.expression.ExpressionsList.CubismExpressionObjects;
		if (cubismExpressionObjects != null && cubismExpressionObjects.Length == 0)
		{
			return;
		}
		if (string.IsNullOrEmpty(expression))
		{
			expression = "Live2D_face_idle";
		}
		if (string.IsNullOrEmpty(resourceName))
		{
			resourceName = this.resourceName;
		}
		string text = resourceName + "@" + expression + ".exp3";
		CubismExpressionData[] cubismExpressionObjects2 = this.expression.ExpressionsList.CubismExpressionObjects;
		for (int i = 0; i < cubismExpressionObjects2.Length; i++)
		{
			if ((bool)cubismExpressionObjects2[i] && cubismExpressionObjects2[i].name == text)
			{
				this.expression.CurrentExpressionIndex = i;
				break;
			}
		}
	}

	public void PlayAnimation(string animationName)
	{
		animator.CrossFade(animationName, 0f, 0);
	}
}
