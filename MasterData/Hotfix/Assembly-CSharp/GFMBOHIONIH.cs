using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GFMBOHIONIH : ScriptableRenderPass
{
	private Material BLAOGJEFMNI;

	public GFMBOHIONIH()
	{
		DNOMGJEAIEJ();
	}

	private void DNOMGJEAIEJ()
	{
		if (BLAOGJEFMNI == null)
		{
			Shader shader = Shader.Find("Hidden/Universal Render Pipeline/Dual Shadow Map Combine");
			if (shader != null)
			{
				BLAOGJEFMNI = new Material(shader);
			}
			else
			{
				Debug.LogError("DualShadowMapCombine shader missing!");
			}
		}
	}

	public void BHAEOCEKPLG()
	{
		CoreUtils.Destroy(BLAOGJEFMNI);
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		DNOMGJEAIEJ();
		if (!(BLAOGJEFMNI == null))
		{
			Camera camera = GJCEDKMLBNI.cameraData.camera;
			CommandBuffer commandBuffer = CommandBufferPool.Get("Dual Shadow Map Combine Pass");
			commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, BLAOGJEFMNI);
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		}
	}
}
