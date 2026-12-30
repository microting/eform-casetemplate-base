// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microting.EntityFrameworkCore.MySql.Infrastructure;

namespace Microting.eFormCaseTemplateBase.Infrastructure.Data.Factories
{
    public class CaseTemplatePnContextFactory : IDesignTimeDbContextFactory<CaseTemplatePnDbContext>
    {
        public CaseTemplatePnDbContext CreateDbContext(string[] args)
        {
            var defaultCs = "Server = localhost; port = 3306; Database = case-mgmt-pn; user = root; Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<CaseTemplatePnDbContext>();
            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                new Version(10, 4, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });

            return new CaseTemplatePnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialMigration --project Microting.eFormCaseTemplateBase --startup-project DBMigrator
        }
    }
}