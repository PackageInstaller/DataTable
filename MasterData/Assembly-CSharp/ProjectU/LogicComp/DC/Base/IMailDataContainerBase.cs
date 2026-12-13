using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DC.Base;

public interface IMailDataContainerBase
{
	void ClearInitedData();

	Mail AddMail(Mail _1);

	void RemoveMail(ulong _1);

	void ClearMailBox();

	Mail FindMailByTemplateId(int _1);

	Mail FindMail(ulong _1);

	void ReadMail(ulong _1, DateTime _1);

	void SetGotAttachments(ulong _1);

	void SetGlobalMailId(int _1);

	int GlobalMailId();

	Mail GetFirstMail();

	int GetMailBoxSize();

	List<Mail> GetMails();
}
