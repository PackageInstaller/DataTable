using System;
using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

[Serializable]
public abstract class BaseSetting
{
	public abstract int TypeIndex { get; }

	public abstract string Name { get; }

	public abstract Mesh GetDefaultMesh();

	public abstract Shader GetDefaultShader(int litType);

	public abstract Vector4 GetPos(Bounds bound);

	public abstract float GetLifetime();

	public virtual float GetScale()
	{
		return 1f;
	}

	public abstract void UpdateProperty(Material mat);

	public virtual void UpdateTimeProperty(Material mat, float time)
	{
	}

	public void UpdateRenderMode(Material mat, RenderMode mode)
	{
		switch (mode)
		{
		case RenderMode.None:
			Utils.ChangeKeyword(mat, "_BILLBOARD", active: false);
			Utils.ChangeKeyword(mat, "_RANDOM_ROTATE", active: false);
			break;
		case RenderMode.Billboard:
			Utils.ChangeKeyword(mat, "_BILLBOARD", active: true);
			Utils.ChangeKeyword(mat, "_RANDOM_ROTATE", active: false);
			break;
		case RenderMode.RandomRotate:
			Utils.ChangeKeyword(mat, "_BILLBOARD", active: false);
			Utils.ChangeKeyword(mat, "_RANDOM_ROTATE", active: true);
			break;
		}
	}
}
