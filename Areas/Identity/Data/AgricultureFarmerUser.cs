using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace AgricultureFarmer.Areas.Identity.Data;

// Add profile data for application users by adding properties to the AgricultureFarmerUser class
public class AgricultureFarmerUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

