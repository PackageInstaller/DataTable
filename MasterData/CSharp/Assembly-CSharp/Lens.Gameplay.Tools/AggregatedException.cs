using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Tools;

public class AggregatedException : CsvException
{
	public List<Exception> m_InnerExceptionsList;

	private int m_MaximumNbrExceptions = 100;

	public AggregatedException(string typeName, string fileName)
		: base(string.Format("There were 1 or more exceptions while reading data using type \"{0}\"." + CsvException.FileNameMessage(fileName), typeName))
	{
		m_InnerExceptionsList = new List<Exception>();
		Data.set_Item((object)"TypeName", (object)typeName);
		Data.set_Item((object)"FileName", (object)fileName);
		Data.set_Item((object)"InnerExceptionsList", (object)m_InnerExceptionsList);
	}

	public void AddException(Exception e)
	{
		m_InnerExceptionsList.Add(e);
		if (m_MaximumNbrExceptions != -1 && m_InnerExceptionsList.Count >= m_MaximumNbrExceptions)
		{
			throw this;
		}
	}

	public void ThrowIfExceptionsStored()
	{
		if (m_InnerExceptionsList.Count > 0)
		{
			throw this;
		}
	}
}
