using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class PropertyHolder
{
	public AvatarFloatProperty p11;

	public AvatarColorProperty p10;

	public AvatarVectorProperty p9;

	public AvatarVectorArrayProperty p8;

	public AvatarTextureProperty p7;

	public AvatarFloatArrayProperty p6;

	public AvatarIntProperty p5;

	public AvatarMatrixProperty p4;

	public AvatarMatrixArrayProperty p3;

	public AvatarComputeBufferProperty p2;

	public AvatarConstantComputeBufferProperty p1;

	public string propertType;

	public AvatarProperty property
	{
		get
		{
			return Get();
		}
		set
		{
			propertType = value.GetType().Name;
			if (value is AvatarFloatProperty)
			{
				p11 = value as AvatarFloatProperty;
			}
			if (value is AvatarColorProperty)
			{
				p10 = value as AvatarColorProperty;
			}
			if (value is AvatarVectorProperty)
			{
				p9 = value as AvatarVectorProperty;
			}
			if (value is AvatarVectorArrayProperty)
			{
				p8 = value as AvatarVectorArrayProperty;
			}
			if (value is AvatarTextureProperty)
			{
				p7 = value as AvatarTextureProperty;
			}
			if (value is AvatarFloatArrayProperty)
			{
				p6 = value as AvatarFloatArrayProperty;
			}
			if (value is AvatarIntProperty)
			{
				p5 = value as AvatarIntProperty;
			}
			if (value is AvatarMatrixProperty)
			{
				p4 = value as AvatarMatrixProperty;
			}
			if (value is AvatarMatrixArrayProperty)
			{
				p3 = value as AvatarMatrixArrayProperty;
			}
			if (value is AvatarComputeBufferProperty)
			{
				p2 = value as AvatarComputeBufferProperty;
			}
			if (value is AvatarConstantComputeBufferProperty)
			{
				p1 = value as AvatarConstantComputeBufferProperty;
			}
		}
	}

	public PropertyHolder(AvatarProperty prop)
	{
		property = prop;
	}

	private AvatarProperty Get()
	{
		if (propertType == "UMAConstantComputeBufferProperty")
		{
			return p1;
		}
		if (propertType == "UMAComputeBufferProperty")
		{
			return p2;
		}
		if (propertType == "UMAMatrixArrayProperty")
		{
			return p3;
		}
		if (propertType == "UMAMatrixProperty")
		{
			return p4;
		}
		if (propertType == "UMAIntProperty")
		{
			return p5;
		}
		if (propertType == "UMAFloatArrayProperty")
		{
			return p6;
		}
		if (propertType == "UMATextureProperty")
		{
			return p7;
		}
		if (propertType == "UMAVectorArrayProperty")
		{
			return p8;
		}
		if (propertType == "UMAVectorProperty")
		{
			return p9;
		}
		if (propertType == "UMAColorProperty")
		{
			return p10;
		}
		if (propertType == "UMAFloatProperty")
		{
			return p11;
		}
		return null;
	}
}
