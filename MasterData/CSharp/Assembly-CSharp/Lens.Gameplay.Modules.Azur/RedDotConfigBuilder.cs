using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RedDotConfigBuilder
{
	private RedDotRenderConfig config;

	public static RedDotConfigBuilder Create(string path)
	{
		return new RedDotConfigBuilder(path);
	}

	public static RedDotConfigBuilder Create(GameObject go)
	{
		return new RedDotConfigBuilder(go);
	}

	private RedDotConfigBuilder(string path)
	{
		config = new RedDotRenderConfig(path);
	}

	private RedDotConfigBuilder(GameObject go)
	{
		config = new RedDotRenderConfig(go);
	}

	public RedDotConfigBuilder SetType(ERedDotRenderType type)
	{
		config.type = type;
		return this;
	}

	public RedDotConfigBuilder SetPosition(ERedDotPosition position)
	{
		config.position = position;
		return this;
	}

	public RedDotConfigBuilder SetOffset(Vector2 offset)
	{
		config.customOffset = offset;
		return this;
	}

	public RedDotConfigBuilder SetScale(Vector3 scale)
	{
		config.customScale = scale;
		return this;
	}

	public RedDotConfigBuilder SetCustomPrefab(string prefabPath)
	{
		config.customPrefabPath = prefabPath;
		config.type = ERedDotRenderType.Custom;
		return this;
	}

	public RedDotRenderConfig Build()
	{
		return config;
	}
}
