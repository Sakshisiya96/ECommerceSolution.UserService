using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.Dto.R;

public record RegisterRequets(string? Email, string? Password, string? PersonName, GenderOption Gender);
