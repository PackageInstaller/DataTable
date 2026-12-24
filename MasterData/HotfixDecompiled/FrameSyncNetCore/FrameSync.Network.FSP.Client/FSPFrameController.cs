namespace FrameSync.Network.FSP.Client
{
	public class FSPFrameController
	{
		private int m_NewestFrameId;

		private int m_BuffSize = 0;

		private bool m_IsInBuffing = false;

		private int m_ClientFrameRateMultiple = 2;

		private bool m_EnableSpeedUp = true;

		private int m_DefaultSpeed = 1;

		private bool m_IsInSpeedUp = false;

		private bool m_EnableAutoBuff = true;

		private int m_AutoBuffCnt = 0;

		private int m_AutoBuffInterval = 15;

		public bool IsInBuffing => m_IsInBuffing;

		public bool IsInSpeedUp => m_IsInSpeedUp;

		public int FrameBufferSize
		{
			get
			{
				return m_BuffSize;
			}
			set
			{
				m_BuffSize = value;
			}
		}

		public int NewestFrameId => m_NewestFrameId;

		public void Start(FSPParam param)
		{
			SetParam(param);
		}

		public void Close()
		{
		}

		public void SetParam(FSPParam param)
		{
			m_ClientFrameRateMultiple = param.clientFrameRateMultiple;
			m_BuffSize = param.frameBufferSize;
			m_EnableSpeedUp = param.enableSpeedUp;
			m_DefaultSpeed = param.defaultSpeed;
			m_EnableAutoBuff = param.enableAutoBuffer;
		}

		public void AddFrameId(int frameId)
		{
			m_NewestFrameId = frameId;
		}

		public int GetFrameSpeed(int curFrameId)
		{
			int num = 0;
			int num2 = m_NewestFrameId - curFrameId;
			if (!m_IsInBuffing)
			{
				if (num2 == 0)
				{
					m_IsInBuffing = true;
					m_AutoBuffCnt = m_AutoBuffInterval;
				}
				else
				{
					num2 -= m_DefaultSpeed;
					int num3 = num2 - m_BuffSize;
					if (num3 >= m_ClientFrameRateMultiple)
					{
						if (m_EnableSpeedUp)
						{
							num = ((num3 > 100) ? 8 : 2);
						}
						else
						{
							num = m_DefaultSpeed;
						}
					}
					else
					{
						num = m_DefaultSpeed;
						if (m_EnableAutoBuff)
						{
							m_AutoBuffCnt--;
							if (m_AutoBuffCnt <= 0)
							{
								m_AutoBuffCnt = m_AutoBuffInterval;
								if (num3 < m_ClientFrameRateMultiple - 1)
								{
									num = 0;
								}
							}
						}
					}
				}
			}
			else
			{
				int num4 = num2 - m_BuffSize;
				if (num4 > 0)
				{
					m_IsInBuffing = false;
				}
			}
			m_IsInSpeedUp = num > m_DefaultSpeed;
			return num;
		}
	}
}
