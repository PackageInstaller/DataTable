using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DC.Base;

public interface IMailDataContainerBase
{
	void ClearInitedData();

	Mail AddMail(Mail p1);

	void RemoveMail(ulong p1);

	void ClearMailBox();

	Mail FindMailByTemplateId(int p1);

	Mail FindMail(ulong p1);

	void ReadMail(ulong p1, DateTime p2);

	void SetGotAttachments(ulong p1);

	void SetGlobalMailId(int p1);

	int GlobalMailId();

	Mail GetFirstMail();

	int GetMailBoxSize();

	List<Mail> GetMails();
}
