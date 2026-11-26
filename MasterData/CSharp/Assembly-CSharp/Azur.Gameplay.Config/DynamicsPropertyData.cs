using Azur.Gameplay.CommonAction;
using Lens.Framework;

namespace Azur.Gameplay.Config;

public class DynamicsPropertyData : IPropertyVariable, IClass
{
	private CommonBlackBoard m_CommonBlackBoard;

	private CommonBlackBoard m_CommonConfigBlackBoard;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public ICommonBlackBoard GetCommonConfigBlackBoard()
	{
		return m_CommonConfigBlackBoard ?? (m_CommonConfigBlackBoard = ClassManager.Get<CommonBlackBoard>());
	}

	public ICommonBlackBoard GetCommonBlackBoard()
	{
		return m_CommonBlackBoard ?? (m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>());
	}

	public void SetConfigData<T>(string name, T value)
	{
		GetCommonConfigBlackBoard().SetValue(name, value);
	}

	public bool GetConfigValue<T>(string name, out T value)
	{
		return GetCommonConfigBlackBoard().GetValue<T>(name, out value);
	}

	public bool GetRuntimeValue<T>(string name, out T value)
	{
		return GetCommonBlackBoard().GetValue<T>(name, out value);
	}

	public void SetRuntimeData<T>(string name, T value)
	{
		GetCommonBlackBoard().SetValue(name, value);
	}

	public void OnReset()
	{
		ClassManager.Free(m_CommonBlackBoard);
		ClassManager.Free(m_CommonConfigBlackBoard);
		m_CommonConfigBlackBoard = null;
		m_CommonBlackBoard = null;
	}
}
