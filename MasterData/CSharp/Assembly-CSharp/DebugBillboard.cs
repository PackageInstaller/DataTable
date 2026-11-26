using System;
using UnityEngine;

[Serializable]
public class DebugBillboard
{
	public Texture m_QuadTexture;

	private Vector3 m_Position;

	private Vector3 m_EulerRotation;

	private float m_Width = 1f;

	private float m_Height = 1f;

	private bool m_IsHidden;

	private bool m_IsBillboard = true;

	public Texture QuadTexture
	{
		get
		{
			return m_QuadTexture;
		}
		set
		{
			m_QuadTexture = value;
		}
	}

	public Vector3 Position
	{
		get
		{
			return m_Position;
		}
		set
		{
			m_Position = value;
		}
	}

	public Vector3 EulerRotation
	{
		get
		{
			return m_EulerRotation;
		}
		set
		{
			m_EulerRotation = value;
		}
	}

	public float Width
	{
		get
		{
			if (m_Width != 0f)
			{
				return m_Width;
			}
			return 1f;
		}
		set
		{
			m_Width = value;
		}
	}

	public float Height
	{
		get
		{
			if (m_Height != 0f)
			{
				return m_Height;
			}
			return 1f;
		}
		set
		{
			m_Height = value;
		}
	}

	public bool IsHidden
	{
		get
		{
			return m_IsHidden;
		}
		set
		{
			m_IsHidden = value;
		}
	}

	public bool IsBillboard
	{
		get
		{
			return m_IsBillboard;
		}
		set
		{
			m_IsBillboard = value;
		}
	}

	public DebugBillboard(Texture QuadTexture)
	{
		m_QuadTexture = QuadTexture;
		m_Width = 1f;
		m_Height = 1f;
		m_IsHidden = true;
	}

	public DebugBillboard(Texture QuadTexture, Vector3 Position, Vector3 EulerRotation)
	{
		m_QuadTexture = QuadTexture;
		m_Position = Position;
		m_EulerRotation = EulerRotation;
	}

	public DebugBillboard(Texture QuadTexture, Vector3 Position, Vector3 EulerRotation, float Width = 1f, float Height = 1f)
	{
		m_QuadTexture = QuadTexture;
		m_Position = Position;
		m_EulerRotation = EulerRotation;
		m_Width = Width;
		m_Height = Height;
	}

	public DebugBillboard(Texture QuadTexture, Vector3 Position, Vector3 EulerRotation, float Width = 1f, float Height = 1f, bool IsHidden = true, bool IsBillboard = true)
	{
		m_QuadTexture = QuadTexture;
		m_Position = Position;
		m_EulerRotation = EulerRotation;
		m_Width = Width;
		m_Height = Height;
		m_IsHidden = IsHidden;
		m_IsBillboard = IsBillboard;
	}
}
