using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class MyTransform : IClass
{
	private MyVector3 m_position;

	private MyQuaternion m_rotation;

	private MyVector3 m_calculatePos;

	private MyQuaternion m_calculateRotation;

	public MyVector3 eulerAngles => rotation.eulerAngles;

	public MyVector3 right
	{
		get
		{
			return m_rotation * MyVector3.right;
		}
		set
		{
		}
	}

	public MyFloat velocity { get; set; }

	public MyVector3 up
	{
		get
		{
			return m_rotation * MyVector3.up;
		}
		set
		{
		}
	}

	public MyVector3 forward
	{
		get
		{
			return m_rotation * MyVector3.forward;
		}
		set
		{
		}
	}

	public MyQuaternion rotation
	{
		get
		{
			return m_rotation;
		}
		set
		{
			m_rotation = value;
		}
	}

	public MyVector3 position
	{
		get
		{
			return m_position;
		}
		set
		{
			m_position = value;
		}
	}

	public MyQuaternion calculateRotation
	{
		get
		{
			return m_calculateRotation;
		}
		set
		{
			m_calculateRotation = value;
		}
	}

	public MyVector3 calculatePosition
	{
		get
		{
			return m_calculatePos;
		}
		set
		{
			m_calculatePos = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void LookAt(MyVector3 dir, MyVector3 upwards)
	{
		m_rotation = MyQuaternion.LookRotation(dir, upwards);
	}

	public void LookAt(MyVector3 dir)
	{
		m_rotation = MyQuaternion.LookRotation(dir, MyVector3.up);
	}

	public void Rotate(MyVector3 eulerAngle)
	{
		MyQuaternion myQuaternion = MyQuaternion.Euler(eulerAngle.x, eulerAngle.y, eulerAngle.z);
		m_rotation *= myQuaternion;
	}

	public void OnReset()
	{
		position = MyVector3.zero;
		rotation = MyQuaternion.identity;
	}
}
